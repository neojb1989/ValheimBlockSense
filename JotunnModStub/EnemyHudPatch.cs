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

                //
                // Default bar color
                //
                Color color =
                    new Color(
                        0.8f,
                        0.1f,
                        0.1f,
                        1f);

                if (CombatState.Predictions.TryGetValue(
                    character,
                    out Prediction prediction))
                {
                    switch (prediction)
                    {
                        case Prediction.Cyan:
                            color = Color.cyan;
                            SetAlertText(
                                alerted,
                                "<color=#00FFFF>!</color>");
                            break;

                        case Prediction.CyanYellow:
                            color = Color.cyan;
                            SetAlertText(
                                alerted,
                                "<color=#00FFFF>!</color><color=#FFFF00>!</color>");
                            break;

                        case Prediction.Yellow:
                            color = Color.yellow;
                            SetAlertText(
                                alerted,
                                "<color=#FFFF00>!!</color>");
                            break;

                        case Prediction.YellowMagenta:
                            color = Color.yellow;
                            SetAlertText(
                                alerted,
                                "<color=#FFFF00>!!</color><color=#FF00FF>!</color>");
                            break;

                        case Prediction.Magenta:
                            color = Color.magenta;
                            SetAlertText(
                                alerted,
                                "<color=#FF00FF>!!!</color>");
                            break;
                    }
                }
                else
                {
                    SetAlertText(
                        alerted,
                        "<color=#FF0000>!</color>");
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