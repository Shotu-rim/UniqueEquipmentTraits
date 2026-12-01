
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace UniqueEquipmentTraits.Generation.RaidGeneration
{
    internal static class UETRaidEquipmentSelector
    {
        private const float PawnChance = 0.005f;

        public static bool TrySelect(
            Pawn pawn,
            out Thing selected)
        {
            selected = null;

            // Validate pawn
            if (pawn == null ||
                pawn.Dead ||
                !pawn.RaceProps.Humanlike)
            {
                return false;
            }

            // Roll once per pawn
            if (!Rand.Chance(PawnChance))
                return false;

            // Prevent multiple UET unique items
            if (HasUETUniqueEquipment(pawn))
                return false;

            List<Thing> candidates = new List<Thing>();

            // Check primary melee weapon
            ThingWithComps primary = pawn.equipment?.Primary;

            if (UETRaidEquipmentEligibility.TryGetVariant(
                primary, out _))
            {
                candidates.Add(primary);
            }

            // Check worn apparel
            if (pawn.apparel != null)
            {
                foreach (Apparel apparel in pawn.apparel.WornApparel)
                {
                    if (UETRaidEquipmentEligibility.TryGetVariant(
                        apparel, out _))
                    {
                        candidates.Add(apparel);
                    }
                }
            }

            // No eligible equipment
            if (candidates.Count == 0)
                return false;

            // Select exactly one item
            selected = candidates.RandomElement();

            return true;
        }

        private static bool HasUETUniqueEquipment(Pawn pawn)
        {
            if (pawn.equipment != null)
            {
                foreach (ThingWithComps equipment
                    in pawn.equipment.AllEquipmentListForReading)
                {
                    if (IsUETUnique(equipment))
                        return true;
                }
            }

            if (pawn.apparel != null)
            {
                foreach (Apparel apparel in pawn.apparel.WornApparel)
                {
                    if (IsUETUnique(apparel))
                        return true;
                }
            }

            return false;
        }

        private static bool IsUETUnique(Thing thing)
        {
            return thing?.def?.defName != null &&
                thing.def.defName.StartsWith(
                    "UET_Unique_",
                    System.StringComparison.Ordinal);
        }
    }
}
