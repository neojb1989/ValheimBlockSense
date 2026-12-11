using HarmonyLib;

namespace JotunnModStub
{
    [HarmonyPatch(typeof(Humanoid), "BlockAttack")]
    public static class BlockAttackLoggerPatch
    {
        static void Prefix(
            Humanoid __instance,
            HitData hit,
            Character attacker)
        {
            if (__instance != Player.m_localPlayer)
                return;

            if (hit == null)
                return;

            string attackerName =
                attacker != null
                    ? attacker.GetHoverName()
                    : "Unknown";

            float difficulty = Game.instance.GetDifficultyDamageScalePlayer(__instance.transform.position);

            //Jotunn.Logger.LogInfo(
            //    $"DIFFICULTY={difficulty:F2} | " +
            //    $"ENEMYDAMAGERATE={Game.m_enemyDamageRate:F2}");

            //Jotunn.Logger.LogInfo(
            //    $"BLOCKATTACK START | " +
            //    $"ATTACKER={attackerName} | " +
            //    $"TOTALDAMAGE={hit.GetTotalDamage():F1} | " +
            //    $"BLOCKABLE={hit.GetTotalBlockableDamage():F1} | " +
            //    $"STAGGERDAMAGE={hit.m_damage.GetTotalStaggerDamage():F1}");
        }

        static void Postfix(
            Humanoid __instance,
            HitData hit,
            Character attacker,
            bool __result)
        {
            if (__instance != Player.m_localPlayer)
                return;

            if (hit == null)
                return;

            var staggerFactorField = AccessTools.Field(typeof(Character), "m_staggerDamageFactor");

            var staggerDamageField = AccessTools.Field(typeof(Character), "m_staggerDamage");

            float staggerFactor = staggerFactorField != null ? (float)staggerFactorField.GetValue(__instance) : -1f;

            float currentStagger = staggerDamageField != null ? (float)staggerDamageField.GetValue(__instance) : -1f;

            float threshold = __instance.GetMaxHealth() * staggerFactor;

            //Jotunn.Logger.LogInfo(
            //    $"ENEMYDAMAGERATE={Game.m_enemyDamageRate:F2}");

            //Jotunn.Logger.LogInfo(
            //    $"BLOCKATTACK END | " +
            //    $"SUCCESS={__result} | " +
            //    $"CURRENTSTAGGER={currentStagger:F1} | " +
            //    $"THRESHOLD={threshold:F1} | " +
            //    $"STAGGERPERCENT={__instance.GetStaggerPercentage():F3}");
        }
    }
}