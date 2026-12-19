using BepInEx;
using HarmonyLib;

namespace DungreedFreeEating
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class FreeEatingPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.github.123412-nertz.dungreed.freeeating";
        public const string PluginName = "Dungreed Free Eating";
        public const string PluginVersion = "1.1.0";

        private Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(EatFoodSatietyPatch));
            harmony.PatchAll(typeof(OvereatingSuppressionPatch));
            Logger.LogInfo(
                "Free Eating enabled: food is not limited by satiety and overeating debuffs are suppressed.");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
}

