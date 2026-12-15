using BetterSleepBruh.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BetterSleepBruh.Patches;

internal static class EnvManPatches
{
    private const float MorningDayFraction = 0.25f;
    private const float DefaultSleepStartFraction = 0.5f;

    public static float GetTrueDayFraction(EnvMan envMan)
    {
        if (envMan == null)
            return 0f;

        if (envMan.m_debugTimeOfDay)
            return envMan.m_debugTime;

        if (ZNet.instance == null || envMan.m_dayLengthSec <= 0L)
            return envMan.GetDayFraction();

        double totalSeconds = ZNet.instance.GetTimeSeconds();
        double dayLen = envMan.m_dayLengthSec;
        double modSeconds = totalSeconds % dayLen;
        if (modSeconds < 0.0)
            modSeconds += dayLen;

        float rawFraction = Mathf.Clamp01((float)(modSeconds / dayLen));
        return envMan.RescaleDayFraction(rawFraction);
    }

    public static bool IsInSleepWindow(EnvMan envMan)
    {
        if (envMan == null || envMan.IsTimeSkipping())
            return false;

        float dayFraction = GetTrueDayFraction(envMan);
        bool useVanilla = ConfigRegistry.UseVanilleSleep != null && ConfigRegistry.UseVanilleSleep.Value;
        float sleepStart = useVanilla
            ? DefaultSleepStartFraction
            : (ConfigRegistry.SleepStart != null ? ConfigRegistry.SleepStart.Value : DefaultSleepStartFraction);
        if (sleepStart < MorningDayFraction)
            return dayFraction < MorningDayFraction && dayFraction >= sleepStart;

        return dayFraction >= sleepStart || dayFraction < MorningDayFraction;
    }

    [HarmonyPatch(typeof(EnvMan), nameof(EnvMan.CalculateCanSleep))]
    private static class CalculateCanSleepPatch
    {
        private static bool Prefix(EnvMan __instance, ref bool __result)
        {
            if (ConfigRegistry.UseVanilleSleep != null && ConfigRegistry.UseVanilleSleep.Value)
                return true;

            if (!IsInSleepWindow(__instance))
            {
                __result = false;
                return false;
            }

            Player localPlayer = Player.m_localPlayer;
            if (localPlayer != null && ZNet.instance != null)
            {
                if (ZNet.instance.GetTimeSeconds() <= localPlayer.m_wakeupTime + __instance.m_sleepCooldownSeconds)
                {
                    __result = false;
                    return false;
                }
            }

            __result = true;
            return false;
        }
    }
}
