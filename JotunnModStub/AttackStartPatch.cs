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

            //if (getCurrentBlockerMethod == null)
            //{
            //    Jotunn.Logger.LogInfo(
            //        "GetCurrentBlocker method not found");
            //    return;
            //}

            var blocker =
                getCurrentBlockerMethod.Invoke(
                    player,
                    null) as ItemDrop.ItemData;

            //if (blocker == null)
            //{
            //    Jotunn.Logger.LogInfo(
            //        "Player has no blocker equipped");
            //    return;
            //}

            var staggerFactorField =
                AccessTools.Field(
                    typeof(Character),
                    "m_staggerDamageFactor");

            //if (staggerFactorField == null)
            //{
            //    Jotunn.Logger.LogInfo(
            //        "Could not find m_staggerDamageFactor");
            //    return;
            //}

            //var damageTypes = weapon.GetDamage();
            //Jotunn.Logger.LogInfo(
            //    $"ATTACKID={attackId} | " +
            //    $"TIME={UnityEngine.Time.time:F2} | " +
            //    $"RAWDAMAGE | " +
            //    $"BLUNT={damageTypes.m_blunt:F1} | " +
            //    $"SLASH={damageTypes.m_slash:F1} | " +
            //    $"PIERCE={damageTypes.m_pierce:F1} | " +
            //    $"LIGHTNING={damageTypes.m_lightning:F1} | " +
            //    $"FIRE={damageTypes.m_fire:F1}");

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

            //Jotunn.Logger.LogInfo(
            //    $"PREDBLOCK={damage:F1} | " +
            //    $"PREDSTAGGER={staggerDamage:F1}");

            //Jotunn.Logger.LogInfo(
            //    $"ENEMYDAMAGERATE={Game.m_enemyDamageRate:F2} | " +
            //    $"LEVELMULT={levelMultiplier:F2} | " +
            //    $"LOCALDAMAGETAKEN={Game.m_localDamgeTakenRate:F2}");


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
            const float ThresholdBuffer = 10f;

            if (blockMargin > warningMargin)
            {
                prediction =
                    Prediction.Cyan;
            }
            else if (blockMargin > ThresholdBuffer)
            {
                prediction =
                    Prediction.CyanYellow;
            }
            else if (parryMargin > warningMargin)
            {
                prediction =
                    Prediction.Yellow;
            }
            else if (parryMargin > ThresholdBuffer)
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

    //        Jotunn.Logger.LogInfo(
    //$"ATTACKINFO | " +
    //$"ANIM={attackAnim} | " +
    //$"TYPE={__instance.m_attackType} | " +
    //$"CHAINLEVELS={__instance.m_attackChainLevels} | " +
    //$"RANDOMANIMS={__instance.m_attackRandomAnimations} | " +
    //$"DMGMULT={__instance.m_damageMultiplier} | " +
    //$"LASTCHAINMULT={__instance.m_lastChainDamageMultiplier}");

    //        Jotunn.Logger.LogInfo(
    //            $"ATTACKID={attackId} | " +
    //            $"ATTACKANIM={attackAnim} | " +
    //            $"TIME={UnityEngine.Time.time:F2} | " +
    //            $"MAXBLOCKED={maxBlockedDamage:F1} | " +
    //            $"MAXHEALTH={maxHealth:F1} | " +
    //            $"LOCALDAMAGETAKEN={Game.m_localDamgeTakenRate:F2} | " +
    //            $"DIFFICULTYMULT={difficultyMultiplier:F2} | " +
    //            $"STAGGERPERCENTAGE={staggerPercentage:F3} | " +
    //            $"CURRENTSTAGGER={currentStaggerDamage:F1} | " +
    //            $"PROJECTEDPARRY={projectedAfterParry:F1} | " +
    //            $"WARNINGMARGIN={warningMargin:F1} | " +
    //            $"STAGGERDAMAGEFACTOR={staggerDamageFactor:F1} | " +
    //            $"STAGGERTHRESHOLD={staggerThreshold:F1} | " +
    //            $"CAPACITY={remainingCapacity:F1} | " +
    //            $"AFTERBLOCK={remainingAfterBlock:F1} | " +
    //            $"AFTERPARRY={remainingAfterParry:F1} | " +
    //            $"ENEMY={character.GetHoverName()} | " +
    //            $"LEVEL={character.GetLevel()} | " +
    //            $"WEAPON={weapon.m_shared.m_name} | " +
    //            $"SHIELD={blocker.m_shared.m_name} | " +
    //            $"PREDICTION={prediction}");

            CombatState.Predictions[
                character] =
                prediction;
        }
    }
}