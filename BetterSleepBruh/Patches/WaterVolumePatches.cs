using System;
using BetterSleepBruh.Components;
using BetterSleepBruh.Configuration;
using HarmonyLib;
using Jotunn.Managers;
using UnityEngine;

namespace BetterSleepBruh.Patches;

internal static class WaterVolumePatches
{
    private const double DaySecondsDouble = 86400.0;
    private const float CalmTransitionRate = 0.5f;
    private const float CalmFullThreshold = 0.9999f;
    private const float PostSleepGraceSeconds = 2.0f;
    private const float InitialSyncGraceSeconds = 1.0f;
    private const double WaterTimeConvergenceRate = 0.02;
    private const double SmallDriftThresholdSeconds = 10.0;
    private const double MaxRealDeltaSeconds = 0.25;
    private const double MinDriftEpsilonSeconds = 0.001;

    private static float _currentCalmFactor = 1.0f;
    private static double _lastCalmRealTime = -1.0;
    private static double _decoupledWaterTime;
    private static double _lastWaterRealTime = -1.0;
    private static bool _hasInitializedWaterTime;
    private static bool _hasSyncedInitialBoost;
    private static float _sleepGraceEndTime = -1f;
    private static bool _wasBoostingLastFrame;

    internal static bool IsCalmingActive => _currentCalmFactor < CalmFullThreshold;

    internal static bool IsBoatProtectionActive =>
        SleepTracker.CurrentExtraRate > 0.0 || IsCalmingActive || Time.time < _sleepGraceEndTime;

    internal static void ResetState()
    {
        _currentCalmFactor = 1.0f;
        _lastCalmRealTime = -1.0;
        _decoupledWaterTime = 0.0;
        _lastWaterRealTime = -1.0;
        _hasInitializedWaterTime = false;
        _hasSyncedInitialBoost = false;
        _sleepGraceEndTime = -1f;
        _wasBoostingLastFrame = false;
    }

    private static void UpdateCalmAndGraceState()
    {
        bool isBoosting = SleepTracker.CurrentExtraRate > 0.0;
        if (_wasBoostingLastFrame && !isBoosting)
        {
            _sleepGraceEndTime = Mathf.Max(_sleepGraceEndTime, Time.time + PostSleepGraceSeconds);
        }

        _wasBoostingLastFrame = isBoosting;

        double now = Time.timeAsDouble;
        double realDt = 0.0;
        if (_lastCalmRealTime < 0.0)
        {
            _lastCalmRealTime = now;
        }
        else if (now > _lastCalmRealTime)
        {
            realDt = Math.Min(now - _lastCalmRealTime, MaxRealDeltaSeconds);
            _lastCalmRealTime = now;
        }

        if (realDt <= 0.0)
            return;

        bool calmEnabled = ConfigRegistry.CalmOceanDuringSleep != null && ConfigRegistry.CalmOceanDuringSleep.Value;
        float target = calmEnabled && isBoosting
            ? (ConfigRegistry.OceanCalmMultiplier != null ? Mathf.Clamp01(ConfigRegistry.OceanCalmMultiplier.Value) : 0.5f)
            : 1.0f;

        _currentCalmFactor = Mathf.MoveTowards(_currentCalmFactor, target, (float)realDt * CalmTransitionRate);
    }

    [HarmonyPatch(typeof(WaterVolume), nameof(WaterVolume.StaticUpdate))]
    private static class StaticUpdatePatch
    {
        private static void Postfix()
        {
            UpdateCalmAndGraceState();

            if (_currentCalmFactor < CalmFullThreshold)
            {
                WaterVolume.s_globalWind1.w *= _currentCalmFactor;
                WaterVolume.s_globalWind2.w *= _currentCalmFactor;
            }
        }
    }

    [HarmonyPatch(typeof(EnvMan), "UpdateWindTransition")]
    private static class EnvManWindTransitionPatch
    {
        private static void Postfix(EnvMan __instance)
        {
            if (GUIManager.IsHeadless())
                return;

            UpdateCalmAndGraceState();

            if (_currentCalmFactor >= CalmFullThreshold)
                return;

            Vector4 wind1 = __instance.m_windDir1;
            wind1.w *= _currentCalmFactor;
            Shader.SetGlobalVector(EnvMan.s_globalWind1, wind1);

            if (__instance.m_windTransitionTimer >= 0f)
            {
                Vector4 wind2 = __instance.m_windDir2;
                wind2.w *= _currentCalmFactor;
                Shader.SetGlobalVector(EnvMan.s_globalWind2, wind2);
            }
        }
    }

    [HarmonyPatch(typeof(WaterVolume), "UpdateWaterTime")]
    private static class UpdateWaterTimePatch
    {
        private static bool Prefix()
        {
            if (ConfigRegistry.DecoupleWaterWaveSpeed == null || !ConfigRegistry.DecoupleWaterWaveSpeed.Value)
            {
                _hasInitializedWaterTime = false;
                _hasSyncedInitialBoost = false;
                _lastWaterRealTime = -1.0;
                return true;
            }

            if (ZNet.instance == null)
                return true;

            double rawTime = ZNet.instance.GetTimeSeconds();
            double adjusted = SleepTracker.HasSyncedBoostTotal
                ? rawTime - SleepTracker.TotalPartialSleepBoostSeconds
                : rawTime;
            double wrappedTarget = adjusted % DaySecondsDouble;
            if (wrappedTarget < 0.0)
                wrappedTarget += DaySecondsDouble;

            double now = Time.timeAsDouble;

            if (!_hasInitializedWaterTime)
            {
                _decoupledWaterTime = wrappedTarget;
                _hasInitializedWaterTime = true;
                _hasSyncedInitialBoost = SleepTracker.HasSyncedBoostTotal;
                _lastWaterRealTime = now;
            }
            else if (!_hasSyncedInitialBoost && SleepTracker.HasSyncedBoostTotal)
            {
                _decoupledWaterTime = wrappedTarget;
                _hasSyncedInitialBoost = true;
                _lastWaterRealTime = now;
                _sleepGraceEndTime = Mathf.Max(_sleepGraceEndTime, Time.time + InitialSyncGraceSeconds);
            }
            else if (EnvMan.instance != null && EnvMan.instance.IsTimeSkipping())
            {
                _decoupledWaterTime = wrappedTarget;
                _lastWaterRealTime = now;
            }
            else if (now > _lastWaterRealTime)
            {
                double realDt = Math.Min(now - _lastWaterRealTime, MaxRealDeltaSeconds);
                _lastWaterRealTime = now;
                _decoupledWaterTime = (_decoupledWaterTime + realDt) % DaySecondsDouble;

                if (SleepTracker.CurrentExtraRate <= 0.0 && SleepTracker.HasSyncedBoostTotal)
                {
                    double diff = wrappedTarget - _decoupledWaterTime;
                    if (diff > DaySecondsDouble * 0.5)
                        diff -= DaySecondsDouble;
                    else if (diff < -DaySecondsDouble * 0.5)
                        diff += DaySecondsDouble;

                    double absDiff = Math.Abs(diff);
                    if (absDiff > SmallDriftThresholdSeconds)
                    {
                        if (Ship.GetLocalShip() == null)
                        {
                            _decoupledWaterTime = wrappedTarget;
                            _sleepGraceEndTime = Mathf.Max(_sleepGraceEndTime, Time.time + InitialSyncGraceSeconds);
                        }
                    }
                    else if (absDiff > MinDriftEpsilonSeconds)
                    {
                        double maxStep = WaterTimeConvergenceRate * realDt;
                        if (absDiff <= maxStep)
                            _decoupledWaterTime = wrappedTarget;
                        else
                            _decoupledWaterTime = (_decoupledWaterTime + Math.Sign(diff) * maxStep) % DaySecondsDouble;

                        if (_decoupledWaterTime < 0.0)
                            _decoupledWaterTime += DaySecondsDouble;
                    }
                }
            }

            float waterTime = (float)_decoupledWaterTime;
            WaterVolume.s_wrappedDayTimeSeconds = waterTime;
            WaterVolume.s_waterTime = waterTime;
            return false;
        }
    }
}
