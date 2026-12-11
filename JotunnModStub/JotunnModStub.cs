using BepInEx;
using HarmonyLib;
using Jotunn.Entities;
using Jotunn.Managers;

namespace BlockSenseMod
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    //[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    internal class BlockSenseMod : BaseUnityPlugin
    {
        public const string PluginGUID = "com.neojb1989.blocksense";
        public const string PluginName = "Block Sense";
        public const string PluginVersion = "1.0.0";
        private Harmony _harmony;
        
        // Use this class to add your own localization to the game
        // https://valheim-modding.github.io/Jotunn/tutorials/localization.html
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private void Awake()
        {
            Configs.Init(Config);
            _harmony = new Harmony("com.neojb.blockpredictor");
            _harmony.PatchAll();
            Logger.LogInfo("Block Predictor Loaded");
        }
    }
}