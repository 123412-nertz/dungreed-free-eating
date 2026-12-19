using HarmonyLib;

namespace DungreedFreeEating
{
    internal static class EatFoodSatietyPatch
    {
        private sealed class EatSnapshot
        {
            internal Player Player;
            internal int Satiety;
            internal int MaxSatiety;
            internal bool WasAte;
        }

        private static EatSnapshot activeSnapshot;

        [HarmonyPatch(typeof(UI_FoodBuffPanel), "EatFood", typeof(UI_FoodIcon))]
        [HarmonyPrefix]
        private static void Prefix(UI_FoodBuffPanel __instance, UI_FoodIcon icon)
        {
            if (icon == null || icon.Food == null || GameManager.Instance == null)
            {
                return;
            }

            Player player = GameManager.Instance.currentPlayer;
            if (player == null)
            {
                return;
            }

            activeSnapshot = new EatSnapshot
            {
                Player = player,
                Satiety = player.satiety,
                MaxSatiety = player.maxSatiety,
                WasAte = icon.Food.ate
            };

            // The original method performs all normal checks. Temporarily opening the
            // satiety gate lets it reach its own HandleFoodEating routine unchanged.
            player.satiety = 0;
            player.maxSatiety = int.MaxValue;
        }

        [HarmonyPatch(typeof(UI_FoodBuffPanel), "EatFood", typeof(UI_FoodIcon))]
        [HarmonyPostfix]
        private static void Postfix(UI_FoodBuffPanel __instance, UI_FoodIcon icon)
        {
            EatSnapshot snapshot = activeSnapshot;
            activeSnapshot = null;
            if (snapshot == null)
            {
                return;
            }

            Player player = snapshot.Player;
            player.maxSatiety = snapshot.MaxSatiety;
            player.satiety = snapshot.Satiety;

            bool wasEaten = !snapshot.WasAte
                && icon != null
                && icon.Food != null
                && icon.Food.ate;

            if (!wasEaten)
            {
                // Re-run the overeating-state update without changing the total.
                player.AddSatiety(0);
                return;
            }

            int satiety = icon.Food.GetSatiety();
            if (satiety > 0 && player.satietyDiscount > 0f)
            {
                satiety -= UnityEngine.Mathf.RoundToInt(
                    (float)satiety * player.satietyDiscount);
                if (satiety < 0)
                {
                    satiety = 0;
                }
            }

            // Preserve the normal satiety increase, even beyond maxSatiety.
            player.AddSatiety(satiety);
        }

        [HarmonyPatch(typeof(UI_FoodBuffPanel), "EatFood", typeof(UI_FoodIcon))]
        [HarmonyFinalizer]
        private static void Finalizer()
        {
            EatSnapshot snapshot = activeSnapshot;
            activeSnapshot = null;
            if (snapshot == null)
            {
                return;
            }

            // If the original method throws, do not leave the player's temporary
            // satiety values behind.
            snapshot.Player.maxSatiety = snapshot.MaxSatiety;
            snapshot.Player.satiety = snapshot.Satiety;
            snapshot.Player.AddSatiety(0);
        }
    }
}

