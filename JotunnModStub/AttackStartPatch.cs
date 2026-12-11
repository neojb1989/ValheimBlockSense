using HarmonyLib;

namespace JotunnModStub
{
    [HarmonyPatch(typeof(Attack), nameof(Attack.Start))]
    public static class AttackStartPatch
    {
        private static long AttackCounter = 0;

        static void Postfix(
            Attack __instance,
            Humanoid character,
            ItemDrop.ItemData weapon,
            bool __result)
        {
            if (!__result)
                return;

            long attackId = ++AttackCounter;

            if (character.IsPlayer())
                return;

            if (weapon == null)
                return;

            Player player = Player.m_localPlayer;

            if (player == null)
                return;

            var getCurrentBlockerMethod =
                AccessTools.Method(
                    typeof(Humanoid),
                    "GetCurrentBlocker");

            var blocker =
                getCurrentBlockerMethod.Invoke(
                    player,
                    null) as ItemDrop.ItemData;

            var staggerFactorField =
                AccessTools.Field(
                    typeof(Character),
                    "m_staggerDamageFactor");

            float staggerDamageFactor =
                (float)staggerFactorField.GetValue(
                    player);

            float levelMultiplier =
                1f +
                UnityEngine.Mathf.Max(
                    0,
                    character.GetLevel() - 1) * 0.5f;

            float damage =
                weapon.GetDamage()
                    .GetTotalBlockableDamage();

            damage *= Game.m_enemyDamageRate;
            damage *= levelMultiplier;

            float staggerDamage =
                weapon.GetDamage()
                    .GetTotalStaggerDamage();

            staggerDamage *= Game.m_enemyDamageRate;
            staggerDamage *= levelMultiplier;

            float skillFactor =
                player.GetSkillFactor(
                    Skills.SkillType.Blocking);

            float blockPower =
                blocker.GetBlockPower(
                    skillFactor);

            float parryPower =
                blockPower *
                blocker.m_shared
                    .m_timedBlockBonus;

            float maxHealth =
                player.GetMaxHealth();

            float staggerPercentage =
                player.GetStaggerPercentage();

            float staggerThreshold =
                maxHealth *
                staggerDamageFactor;

            float remainingCapacity =
                staggerThreshold *
                (1f - staggerPercentage);

            float remainingAfterBlock =
                HitData.DamageTypes.ApplyArmor(
                    staggerDamage,
                    blockPower);

            float remainingAfterParry =
                HitData.DamageTypes.ApplyArmor(
                    staggerDamage,
                    parryPower);

            float blockMargin =
                remainingCapacity -
                remainingAfterBlock;

            float parryMargin =
                remainingCapacity -
                remainingAfterParry;

            float warningMargin =
                UnityEngine.Mathf.Max(
                    10f,
                    staggerDamage * 0.25f);

            Prediction prediction;

            float thresholdBuffer =
                Configs.ThresholdBuffer.Value;

            if (blockMargin > warningMargin)
            {
                prediction =
                    Prediction.Cyan;
            }
            else if (blockMargin > thresholdBuffer)
            {
                prediction =
                    Prediction.CyanYellow;
            }
            else if (parryMargin > warningMargin)
            {
                prediction =
                    Prediction.Yellow;
            }
            else if (parryMargin > thresholdBuffer)
            {
                prediction =
                    Prediction.YellowMagenta;
            }
            else
            {
                prediction =
                    Prediction.Magenta;
            }

            float currentStaggerDamage =
                staggerThreshold *
                staggerPercentage;

            float projectedAfterParry =
                currentStaggerDamage +
                remainingAfterParry;

            float difficultyMultiplier =
                Game.instance
                    .GetDifficultyDamageScalePlayer(
                        player.transform.position);

            float maxBlockedDamage =
                staggerThreshold +
                parryPower;

            var animationField =
                AccessTools.Field(
                    typeof(Attack),
                    "m_attackAnimation");

            string attackAnim =
                animationField?.GetValue(
                    __instance)
                    ?.ToString()
                ?? "UNKNOWN";

            CombatState.Predictions[
                character] =
                prediction;
        }
    }
}