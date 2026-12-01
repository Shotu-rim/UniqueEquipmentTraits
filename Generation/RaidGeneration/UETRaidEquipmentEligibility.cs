using RimWorld;
using Verse;
using UniqueEquipmentTraits.Utilities;

namespace UniqueEquipmentTraits.Generation.RaidGeneration
{
    /// <summary>
    /// Performs preliminary eligibility checks for raid
    /// equipment conversion, independently of source quality.
    /// </summary>
    public static class UETRaidEquipmentEligibility
    {
        public static bool TryGetVariant(
            Thing original,
            out ThingDef variant)
        {
            variant = null;

            if (original == null ||
                original.Destroyed ||
                original.def == null)
            {
                return false;
            }

            // Only melee weapons and apparel
            if (!original.def.IsMeleeWeapon &&
                !(original is Apparel))
            {
                return false;
            }

            // Never convert existing unique equipment
            if (original.TryGetComp<CompUniqueWeapon>() != null)
                return false;

            // Source must support quality
            if (original.TryGetComp<CompQuality>() == null)
                return false;

            // Preserve biocoded equipment
            if (CompBiocodable.IsBiocoded(original))
                return false;

            // Preserve persona weapons
            if (original.TryGetComp<CompBladelinkWeapon>() != null)
                return false;

            // Validate melee equipment
            if (original.def.IsMeleeWeapon)
            {
                if (original.def.equipmentType != EquipmentType.Primary ||
                    original.TryGetComp<CompEquippable>() == null)
                {
                    return false;
                }
            }

            // Resolve the registered UET variant
            variant = UETWorldConversionDefResolver.Resolve(
                original.def);

            return variant != null;
        }
    }
}