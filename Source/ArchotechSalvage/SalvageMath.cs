using System;

namespace ArchotechSalvage
{
    /// <summary>The numbers only, with nothing from the game, so they can be tested on their own.</summary>
    public static class SalvageMath
    {
        /// <summary>0 to 1. Only 1 for crafting 20 with full disassembly efficiency.</summary>
        public static float Mastery(float craftingLevel, float efficiency, float fullEfficiency)
        {
            float skill = Clamp01(craftingLevel / 20f);
            float stat = fullEfficiency > 0f ? Clamp01(efficiency / fullEfficiency) : 1f;
            return skill * stat;
        }

        /// <summary>
        /// Average fragments from one mech. The guaranteed ones are certain, and the rest depend on mastery.
        /// Higher tiers punish low mastery harder.
        /// </summary>
        public static float Expected(int tier, int guaranteed, float mastery, float difficultyPerTier)
        {
            if (tier <= 0) return 0f;
            int certain = Math.Min(Math.Max(guaranteed, 0), tier);
            if (mastery <= 0f) return certain;
            return certain + (tier - certain) * (float)Math.Pow(Clamp01(mastery), tier * difficultyPerTier);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
