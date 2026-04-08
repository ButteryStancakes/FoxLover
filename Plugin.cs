using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace FoxLover
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        const string PLUGIN_GUID = "butterystancakes.lethalcompany.foxlover", PLUGIN_NAME = "Fox Lover", PLUGIN_VERSION = "1.0.0";
        internal static new ManualLogSource Logger;

        internal static ConfigEntry<int> configIterations;
        internal static ConfigEntry<bool> configIgnoreCanSpawnMold;

        void Awake()
        {
            Logger = base.Logger;

            configIterations = Config.Bind(
                "Misc",
                "Iterations",
                5,
                new ConfigDescription(
                    "All moons with fewer growth stages than this value will immediately get increased to this amount.",
                    new AcceptableValueRange<int>(0, 35)));

            configIgnoreCanSpawnMold = Config.Bind(
                "Misc",
                "Ignore canSpawnMold",
                false,
                "This will force moons which disable the \"canSpawnMold\" flag (including Gordion) to grow shrouds anyway.");

            new Harmony(PLUGIN_GUID).PatchAll();

            Logger.LogInfo($"{PLUGIN_NAME} v{PLUGIN_VERSION} loaded");
        }
    }

    [HarmonyPatch]
    static class Patches
    {
        [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.LoadPlanetsMoldSpreadData))]
        [HarmonyPostfix]
        static void StartOfRound_Post_LoadPlanetsMoldSpreadData(StartOfRound __instance)
        {
            foreach (SelectableLevel level in __instance.levels)
            {
                if (!level.canSpawnMold && !Plugin.configIgnoreCanSpawnMold.Value)
                    continue;

                if (level.moldSpreadIterations < Plugin.configIterations.Value)
                    level.moldSpreadIterations = Plugin.configIterations.Value;
            }
        }
    }
}