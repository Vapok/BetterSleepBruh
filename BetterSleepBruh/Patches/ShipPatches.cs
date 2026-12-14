using BetterSleepBruh.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BetterSleepBruh.Patches;

internal static class ShipPatches
{
    [HarmonyPatch(typeof(Ship), "UpdateWaterForce")]
    private static class UpdateWaterForcePatch
    {
        private static bool Prefix(Ship __instance, float depth, float time)
        {
            if (!WaterVolumePatches.IsBoatProtectionActive)
                return true;

            bool preventDamage = ConfigRegistry.PreventBoatSleepImpactDamage != null && ConfigRegistry.PreventBoatSleepImpactDamage.Value;
            bool suppressShake = ConfigRegistry.SuppressBoatImpactScreenShake != null && ConfigRegistry.SuppressBoatImpactScreenShake.Value;

            if (!preventDamage && !suppressShake)
                return true;

            if (preventDamage && suppressShake)
            {
                __instance.m_lastDepth = depth;
                __instance.m_lastUpdateWaterForceTime = time;
                return false;
            }

            float deltaDepth = depth - __instance.m_lastDepth;
            float deltaTime = time - __instance.m_lastUpdateWaterForceTime;
            __instance.m_lastDepth = depth;
            __instance.m_lastUpdateWaterForceTime = time;

            if (deltaTime <= 0f)
                return false;

            float velocity = deltaDepth / deltaTime;
            if (!(velocity > 0f) && Utils.Abs(velocity) > __instance.m_minWaterImpactForce && time - __instance.m_lastWaterImpactTime > __instance.m_minWaterImpactInterval)
            {
                __instance.m_lastWaterImpactTime = time;
                if (!suppressShake)
                {
                    __instance.m_waterImpactEffect.Create(__instance.transform.position, __instance.transform.rotation);
                }

                if (!preventDamage && __instance.m_players.Count > 0 && __instance.m_destructible != null)
                {
                    HitData hitData = new HitData();
                    hitData.m_damage.m_blunt = __instance.m_waterImpactDamage;
                    hitData.m_point = __instance.transform.position;
                    hitData.m_dir = Vector3.up;
                    __instance.m_destructible.Damage(hitData);
                }
            }

            return false;
        }
    }
}
