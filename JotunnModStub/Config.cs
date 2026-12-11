using BepInEx.Configuration;
using UnityEngine;

namespace JotunnModStub
{
    public static class Configs
    {
        public static ConfigEntry<float> ThresholdBuffer;

        public static ConfigEntry<string> BlockHex;
        public static ConfigEntry<string> ParryHex;
        public static ConfigEntry<string> DodgeHex;
        public static ConfigEntry<string> DefaultHex;

        public static ConfigEntry<bool> EnableDebugLogs;

        public static void Init(ConfigFile config)
        {
            ThresholdBuffer =
                config.Bind(
                    "General",
                    "ThresholdBuffer",
                    10f,
                    "Safety buffer before a prediction is considered safe.");

            BlockHex =
                config.Bind(
                    "Colors",
                    "BlockHex",
                    "#00FF00",
                    "Color used for safe block warnings.");

            ParryHex =
                config.Bind(
                    "Colors",
                    "ParryHex",
                    "#FFFF00",
                    "Color used for parry warnings.");

            DodgeHex =
                config.Bind(
                    "Colors",
                    "DodgeHex",
                    "#FF8800",
                    "Color used for dodge warnings.");

            DefaultHex =
                config.Bind(
                    "Colors",
                    "DefaultHex",
                    "#FF0000",
                    "Default enemy alert color.");

            EnableDebugLogs =
                config.Bind(
                    "Debug",
                    "EnableLogs",
                    false,
                    "Enable verbose combat logging.");
        }

        public static Color ParseColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(
                    hex,
                    out Color color))
            {
                return color;
            }

            return Color.white;
        }
    }
}