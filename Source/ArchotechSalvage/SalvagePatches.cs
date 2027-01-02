using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ArchotechSalvage
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            new Harmony("tm4.MechanoidUpgradesFromScrapToArchotech").PatchAll(typeof(Startup).Assembly);
        }
    }

    /// <summary>Replaces the fixed fragment of the salvage recipe with one that depends on the mech and the worker.</summary>
    [HarmonyPatch(typeof(GenRecipe), nameof(GenRecipe.MakeRecipeProducts))]
    public static class GenRecipe_MakeRecipeProducts
    {
        public static IEnumerable<Thing> Postfix(IEnumerable<Thing> __result, RecipeDef recipeDef, Pawn worker, List<Thing> ingredients)
        {
            FragmentSalvageDef settings = MechTiers.Settings;
            if (settings?.fragment == null || worker == null || !settings.recipes.Contains(recipeDef)) return __result;

            ThingDef mech = null;
            foreach (Thing ingredient in ingredients)
            {
                if (ingredient is Corpse corpse && corpse.InnerPawn != null && corpse.InnerPawn.RaceProps.IsMechanoid)
                {
                    mech = corpse.InnerPawn.def;
                    break;
                }
            }
            return mech == null ? __result : Replace(__result, settings, recipeDef, worker, mech);
        }

        private static IEnumerable<Thing> Replace(IEnumerable<Thing> products, FragmentSalvageDef settings, RecipeDef recipe, Pawn worker, ThingDef mech)
        {
            int count = GenMath.RoundRandom(Expected(settings, recipe, worker, mech));
            bool replaced = false;
            foreach (Thing product in products)
            {
                // Only the recipe's own fragment. It comes before anything from the mech's body.
                if (!replaced && product.def == settings.fragment)
                {
                    replaced = true;
                    if (count <= 0) continue;
                    product.stackCount = Math.Min(count, product.def.stackLimit);
                }
                yield return product;
            }
        }

        private static float Expected(FragmentSalvageDef settings, RecipeDef recipe, Pawn worker, ThingDef mech)
        {
            float level = worker.skills != null
                ? worker.skills.GetSkill(SkillDefOf.Crafting).Level
                : worker.RaceProps.mechFixedSkillLevel;
            StatDef stat = recipe.efficiencyStat;
            float efficiency = stat != null ? worker.GetStatValue(stat) : 1f;
            int guaranteed = level >= settings.guaranteedSkill ? settings.guaranteedFragments : 0;
            return SalvageMath.Expected(MechTiers.TierOf(mech), guaranteed, SalvageMath.Mastery(level, efficiency, FullEfficiency(settings, stat)), settings.difficultyPerTier);
        }

        private static float FullEfficiency(FragmentSalvageDef settings, StatDef stat)
        {
            float full = ModsConfig.IsActive(settings.expertiseMod) ? settings.fullEfficiencyWithExpertise : settings.fullEfficiency;
            // Some mods cap this stat. Without this, a full refund would be out of reach.
            return stat != null ? Mathf.Min(full, stat.maxValue) : full;
        }
    }

    /// <summary>Shows the most fragments a mech can give on its info card.</summary>
    [HarmonyPatch(typeof(ThingDef), nameof(ThingDef.SpecialDisplayStats))]
    public static class ThingDef_SpecialDisplayStats
    {
        public static IEnumerable<StatDrawEntry> Postfix(IEnumerable<StatDrawEntry> __result, ThingDef __instance)
        {
            foreach (StatDrawEntry entry in __result) yield return entry;
            if (MechTiers.Settings == null || __instance.race == null || !__instance.race.IsMechanoid) yield break;
            yield return new StatDrawEntry(StatCategoryDefOf.Mechanoid, "MUAE_Fragments".Translate(),
                Amount(MechTiers.TierOf(__instance)), "MUAE_FragmentsDesc".Translate(), 100);
        }

        private static string Amount(int tier) => tier > 0 ? "MUAE_UpTo".Translate(tier).ToString() : "0";
    }
}
