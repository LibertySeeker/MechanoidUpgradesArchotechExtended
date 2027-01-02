using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ArchotechSalvage
{
    /// <summary>Finds the tech tier of each mech: basic 0, standard 1, high 2, ultra 3, beyond 4 and 5.</summary>
    public static class MechTiers
    {
        private static FragmentSalvageDef settings;
        private static Dictionary<ThingDef, ResearchProjectDef> researchOf;
        private static readonly Dictionary<ThingDef, int> cache = new Dictionary<ThingDef, int>();

        public static FragmentSalvageDef Settings =>
            settings ?? (settings = DefDatabase<FragmentSalvageDef>.AllDefsListForReading.FirstOrDefault());

        public static int TierOf(ThingDef mech)
        {
            if (!cache.TryGetValue(mech, out int tier))
            {
                tier = Math.Min(Compute(mech), Settings.maxTier);
                cache[mech] = tier;
            }
            return tier;
        }

        private static int Compute(ThingDef mech)
        {
            if (Find(Settings.mechTiers, mech.defName, out int tier)) return tier;
            if (mech.race.IsDrone) return 0;

            if (researchOf == null) researchOf = GestationResearch();
            if (researchOf.TryGetValue(mech, out ResearchProjectDef research))
            {
                int? found = ResearchTier(research, new HashSet<ResearchProjectDef>());
                if (found.HasValue) return found.Value;
            }

            // Nobody can gestate it, so its size is the best hint left.
            string weight = mech.race.mechWeightClass?.defName;
            return weight != null && Find(Settings.weightClassTiers, weight, out tier) ? tier : 1;
        }

        /// <summary>A project that isn't a known tier itself counts as one step past the best tier it needs.</summary>
        private static int? ResearchTier(ResearchProjectDef research, HashSet<ResearchProjectDef> path)
        {
            if (Find(Settings.researchTiers, research.defName, out int tier)) return tier;
            if (research.prerequisites == null || !path.Add(research)) return null;
            int? best = null;
            foreach (ResearchProjectDef prerequisite in research.prerequisites)
            {
                int? t = ResearchTier(prerequisite, path);
                if (t.HasValue && (best == null || t > best)) best = t;
            }
            path.Remove(research);
            return best + 1;
        }

        private static Dictionary<ThingDef, ResearchProjectDef> GestationResearch()
        {
            var result = new Dictionary<ThingDef, ResearchProjectDef>();
            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                ResearchProjectDef research = recipe.researchPrerequisite ?? recipe.researchPrerequisites?.FirstOrDefault();
                if (research == null || recipe.products == null) continue;
                foreach (ThingDefCountClass product in recipe.products)
                {
                    if (product.thingDef?.race != null) result.TryAdd(product.thingDef, research);
                }
            }
            return result;
        }

        private static bool Find(List<NameTier> list, string name, out int tier)
        {
            foreach (NameTier entry in list)
            {
                if (entry.name == name)
                {
                    tier = entry.tier;
                    return true;
                }
            }
            tier = 0;
            return false;
        }
    }
}
