using System;
using BetterSleepBruh.Components;
using BetterSleepBruh.Configuration;
using HarmonyLib;

namespace BetterSleepBruh.Patches;

internal static class ZNetPatches
{
    private static float _timeSyncTimer;
    private const float TimeSyncInterval = 0.25f;

    [HarmonyPatch(typeof(ZNet), nameof(ZNet.UpdateNetTime))]
    private static class UpdateNetTime
    {
        private static void Postfix(ZNet __instance, float dt)
        {
            if (!__instance.IsServer()) return;
            if (__instance.GetNrOfPlayers() <= 0) return;
            if (SleepTracker.Instance == null) return;
            if (!SleepTracker.Instance.Enabled) return;

            double extraRate = SleepTracker.CurrentExtraRate;
            if (extraRate <= 0.0)
            {
                FlushPeerSync(__instance);
                return;
            }

            if (EnvMan.instance == null || !EnvManPatches.IsInSleepWindow(EnvMan.instance))
            {
                FlushPeerSync(__instance);
                SleepTracker.Instance.HandleMorningReached();
                return;
            }

            double time = __instance.GetTimeSeconds();
            double morningStartSec = SleepTracker.GetNextMorningCapSeconds();

            if (double.IsPositiveInfinity(morningStartSec))
            {
                double fallbackBoost = dt * extraRate;
                __instance.SetNetTime(time + fallbackBoost);
                if (fallbackBoost > 0.0)
                {
                    SleepTracker.TotalPartialSleepBoostSeconds += fallbackBoost;
                    SyncNetTimeToPeers(__instance, dt);
                }
                return;
            }

            if (time >= morningStartSec)
            {
                FlushPeerSync(__instance);
                SleepTracker.Instance.HandleMorningReached();
                return;
            }

            double remainingToMorning = morningStartSec - time;
            double effectiveExtraRate = extraRate;
            float fadeReal = ConfigRegistry.BoostFadeRealSecondsBeforeMorning != null
                ? ConfigRegistry.BoostFadeRealSecondsBeforeMorning.Value
                : 2f;

            if (fadeReal > 0.0f)
            {
                double totalRate = 1.0 + extraRate;
                double fadeWindowGame = fadeReal * totalRate;
                if (remainingToMorning < fadeWindowGame)
                    effectiveExtraRate = extraRate * (remainingToMorning / fadeWindowGame);
            }

            double boostDelta = dt * effectiveExtraRate;
            double appliedBoost = Math.Min(boostDelta, remainingToMorning);
            double newTime = time + appliedBoost;
            __instance.SetNetTime(newTime);

            if (appliedBoost > 0.0)
            {
                SleepTracker.TotalPartialSleepBoostSeconds += appliedBoost;
            }

            if (newTime >= morningStartSec)
            {
                _timeSyncTimer = TimeSyncInterval;
                SyncNetTimeToPeers(__instance, 0f);
                _timeSyncTimer = 0f;
                SleepTracker.Instance.HandleMorningReached();
            }
            else if (appliedBoost > 0.0)
            {
                SyncNetTimeToPeers(__instance, dt);
            }
        }

        private static void FlushPeerSync(ZNet znet)
        {
            if (_timeSyncTimer > 0f)
            {
                _timeSyncTimer = TimeSyncInterval;
                SyncNetTimeToPeers(znet, 0f);
            }
            _timeSyncTimer = 0f;
        }

        private static void SyncNetTimeToPeers(ZNet znet, float dt)
        {
            if (znet.m_peers == null || znet.m_peers.Count == 0)
                return;

            _timeSyncTimer += dt;
            if (_timeSyncTimer < TimeSyncInterval)
                return;

            _timeSyncTimer = 0f;
            double netTime = znet.GetTimeSeconds();
            for (int i = 0; i < znet.m_peers.Count; i++)
            {
                ZNetPeer peer = znet.m_peers[i];
                if (peer != null && peer.IsReady() && peer.m_rpc != null)
                {
                    peer.m_rpc.Invoke("NetTime", (object)netTime);
                }
            }

            if (ZRoutedRpc.instance != null)
            {
                ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "BSB_SyncSleepBoostTotal", SleepTracker.TotalPartialSleepBoostSeconds);
            }
        }
    }

    [HarmonyPatch(typeof(ZNet), "SaveWorld")]
    private static class SaveWorldPatch
    {
        private static void Postfix()
        {
            SleepTracker.SaveData();
        }
    }
}
