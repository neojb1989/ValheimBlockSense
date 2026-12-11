using HarmonyLib;

namespace JotunnModStub
{
    [HarmonyPatch(typeof(Attack), nameof(Attack.Stop))]
    public static class AttackStopPatch
    {
        static void Prefix(Attack __instance)
        {
            var characterField =
                AccessTools.Field(
                    typeof(Attack),
                    "m_character");

            if (characterField == null)
                return;

            Character character =
                characterField.GetValue(
                    __instance) as Character;

            if (character == null)
                return;

            CombatState.Predictions.Remove(
                character);
        }
    }
}