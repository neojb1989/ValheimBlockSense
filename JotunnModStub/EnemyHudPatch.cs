using HarmonyLib;
using System.Collections;
using TMPro;
using UnityEngine;

namespace JotunnModStub
{
    [HarmonyPatch(typeof(EnemyHud), "UpdateHuds")]
    public static class EnemyHudPatch
    {
        static void Postfix(EnemyHud __instance)
        {
            var hudsField =
                AccessTools.Field(
                    typeof(EnemyHud),
                    "m_huds");

            if (hudsField == null)
                return;

            var huds =
                hudsField.GetValue(__instance)
                as IDictionary;

            if (huds == null)
                return;

            foreach (DictionaryEntry entry in huds)
            {
                Character character =
                    entry.Key as Character;

                if (character == null)
                    continue;

                object hudData = entry.Value;

                var healthFastField =
                    AccessTools.Field(
                        hudData.GetType(),
                        "m_healthFast");

                var alertedField =
                    AccessTools.Field(
                        hudData.GetType(),
                        "m_alerted");

                if (healthFastField == null ||
                    alertedField == null)
                {
                    continue;
                }

                var healthBar =
                    healthFastField.GetValue(hudData);

                var alerted =
                    alertedField.GetValue(hudData)
                    as RectTransform;

                if (healthBar == null)
                    continue;

                Color color =
                    Configs.ParseColor(
                        Configs.DefaultHex.Value);

                if (CombatState.Predictions.TryGetValue(
                    character,
                    out Prediction prediction))
                {
                    switch (prediction)
                    {
                        case Prediction.Cyan:

                            color =
                                Configs.ParseColor(
                                    Configs.BlockHex.Value);

                            SetAlertText(
                                alerted,
                                $"<color={Configs.BlockHex.Value}>!</color>");
                            break;

                        case Prediction.CyanYellow:

                            color =
                                Configs.ParseColor(
                                    Configs.BlockHex.Value);

                            SetAlertText(
                                alerted,
                                $"<color={Configs.BlockHex.Value}>!</color>" +
                                $"<color={Configs.ParryHex.Value}>!</color>");
                            break;

                        case Prediction.Yellow:

                            color =
                                Configs.ParseColor(
                                    Configs.ParryHex.Value);

                            SetAlertText(
                                alerted,
                                $"<color={Configs.ParryHex.Value}>!!</color>");
                            break;

                        case Prediction.YellowMagenta:

                            color =
                                Configs.ParseColor(
                                    Configs.ParryHex.Value);

                            SetAlertText(
                                alerted,
                                $"<color={Configs.ParryHex.Value}>!!</color>" +
                                $"<color={Configs.DodgeHex.Value}>!</color>");
                            break;

                        case Prediction.Magenta:

                            color =
                                Configs.ParseColor(
                                    Configs.DodgeHex.Value);

                            SetAlertText(
                                alerted,
                                $"<color={Configs.DodgeHex.Value}>!!!</color>");
                            break;
                    }
                }
                else
                {
                    SetAlertText(
                        alerted,
                        $"<color={Configs.DefaultHex.Value}>!</color>");
                }

                var setColorMethod =
                    AccessTools.Method(
                        healthBar.GetType(),
                        "SetColor");

                if (setColorMethod == null)
                    continue;

                setColorMethod.Invoke(
                    healthBar,
                    new object[] { color });
            }
        }

        private static void SetAlertText(
            RectTransform alerted,
            string text)
        {
            if (alerted == null)
                return;

            var tmp =
                alerted.GetComponent<TextMeshProUGUI>();

            if (tmp == null)
                return;

            tmp.text = text;
        }
    }
}