using System.Reflection;
using HarmonyLib;

namespace DungreedFreeEating
{
    internal static class OvereatingSuppressionPatch
    {
        private static readonly MethodInfo UpdateOvereatingMethod =
            AccessTools.Method(typeof(Player), "UpdateOvereating");

        [HarmonyPatch(typeof(Player), "UpdateOvereating")]
        [HarmonyPrefix]
        private static bool Prefix(Player __instance)
        {
            if (__instance.satiety <= __instance.maxSatiety)
            {
                return true;
            }

            // Let the original method observe a non-overeating value briefly so it
            // clears any existing overeating UI and status effect, then restore the
            // real value and suppress application of a new debuff.
            int actualSatiety = __instance.satiety;
            __instance.satiety = __instance.maxSatiety;
            try
            {
                UpdateOvereatingMethod.Invoke(__instance, null);
            }
            finally
            {
                __instance.satiety = actualSatiety;
            }

            return false;
        }
    }
}

