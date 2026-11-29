using RimWorld;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    /// <summary>
    /// Classifies body parts into armor trait categories using anatomical groups,
    /// body part tags, and ancestor fallbacks for non-standard anatomies.
    /// Other mods can use GetCategory() to determine the appropriate armor
    /// category for custom body parts and armor trait compatibility.
    /// </summary>
    public static class ArmorTraitAnatomy
    {
        public static ArmorTraitCategory GetCategory(
            BodyPartRecord part)
        {
            if (part?.def == null)
                return ArmorTraitCategory.None;

            // Anatomical group has priority
            ArmorTraitCategory category =
                GetCategoryFromGroups(part);

            if (category != ArmorTraitCategory.None)
                return category;

            // Use tags of actual body part
            category = GetCategoryFromTags(part);

            if (category != ArmorTraitCategory.None)
                return category;

            // Fallback for non-standard body. Prefer ancestor groups over ancestor tags
            for (BodyPartRecord current = part.parent;
                 current != null;
                 current = current.parent)
            {
                category = GetCategoryFromGroups(current);

                if (category != ArmorTraitCategory.None)
                    return category;
            }

            for (BodyPartRecord current = part.parent;
                 current != null;
                 current = current.parent)
            {
                category = GetCategoryFromTags(current);

                if (category != ArmorTraitCategory.None)
                    return category;
            }

            return ArmorTraitCategory.None;
        }

        private static ArmorTraitCategory GetCategoryFromGroups(
            BodyPartRecord part)
        {
            if (part?.groups == null)
                return ArmorTraitCategory.None;

            foreach (BodyPartGroupDef group in part.groups)
            {
                if (group == null)
                    continue;

                switch (group.defName)
                {
                    case "UpperHead":
                    case "FullHead":
                        return ArmorTraitCategory.Helmet;

                    case "Neck":
                        return ArmorTraitCategory.Neck;

                    case "Shoulders":
                        return ArmorTraitCategory.Shoulders;

                    case "Torso":
                        return ArmorTraitCategory.Torso;

                    case "Arms":
                        return ArmorTraitCategory.Arms;

                    case "Hands":
                    case "LeftHand":
                    case "RightHand":
                        return ArmorTraitCategory.Hands;

                    case "Waist":
                        return ArmorTraitCategory.Waist;

                    case "Legs":
                        return ArmorTraitCategory.Legs;

                    case "Feet":
                        return ArmorTraitCategory.Feet;
                }
            }

            return ArmorTraitCategory.None;
        }

        /// <summary>
        /// Returns a stable category identifier used by persistent
        /// armor trait state. Do not localize these values.
        /// </summary>
        public static string GetDisplayCategory(
            BodyPartRecord part)
        {
            ArmorTraitCategory category = GetCategory(part);

            switch (category)
            {
                case ArmorTraitCategory.Helmet:
                    return "Head";

                case ArmorTraitCategory.Neck:
                    return "Neck";

                case ArmorTraitCategory.Shoulders:
                    return "Shoulder";

                case ArmorTraitCategory.Torso:
                    return "Torso";

                case ArmorTraitCategory.Arms:
                    return "Arms";

                case ArmorTraitCategory.Hands:
                    return "Hands";

                case ArmorTraitCategory.Waist:
                    return "Waist";

                case ArmorTraitCategory.Legs:
                    return "Legs";

                case ArmorTraitCategory.Feet:
                    return "Feet";

                default:
                    return "Body";
            }
        }

        /// <summary>
        /// Converts a stored category identifier into a localized
        /// display label without modifying persistent state.
        /// </summary>
        public static string GetLocalizedDisplayCategory(
            string category)
        {
            if (string.IsNullOrEmpty(category))
                return category;

            switch (category)
            {
                case "Head":
                    return "UET_Common_BodyCategoryHead".Translate();

                case "Neck":
                    return "UET_Common_BodyCategoryNeck".Translate();

                case "Shoulder":
                    return "UET_Common_BodyCategoryShoulder".Translate();

                case "Shoulders":
                    return "UET_Common_BodyCategoryShoulders".Translate();

                case "Torso":
                    return "UET_Common_BodyCategoryTorso".Translate();

                case "Arms":
                    return "UET_Common_BodyCategoryArms".Translate();

                case "Hands":
                    return "UET_Common_BodyCategoryHands".Translate();

                case "Waist":
                    return "UET_Common_BodyCategoryWaist".Translate();

                case "Legs":
                    return "UET_Common_BodyCategoryLegs".Translate();

                case "Feet":
                    return "UET_Common_BodyCategoryFeet".Translate();

                case "Body":
                    return "UET_Common_BodyCategoryBody".Translate();

                default:
                    return category;
            }
        }

        private static ArmorTraitCategory GetCategoryFromTags(
            BodyPartRecord part)
        {
            if (part?.def == null)
                return ArmorTraitCategory.None;

            if (HasTag(part,
                BodyPartTagDefOf.ManipulationLimbDigit))
                return ArmorTraitCategory.Hands;

            if (HasTag(part,
                BodyPartTagDefOf.MovingLimbDigit))
                return ArmorTraitCategory.Feet;

            if (HasTag(part,
                    BodyPartTagDefOf.ManipulationLimbCore) ||
                HasTag(part,
                    BodyPartTagDefOf.ManipulationLimbSegment))
                return ArmorTraitCategory.Arms;

            if (HasTag(part,
                    BodyPartTagDefOf.MovingLimbCore) ||
                HasTag(part,
                    BodyPartTagDefOf.MovingLimbSegment))
                return ArmorTraitCategory.Legs;

            return ArmorTraitCategory.None;
        }

        private static bool HasTag(
            BodyPartRecord part,
            BodyPartTagDef tag)
        {
            return part?.def?.tags != null &&
                   tag != null &&
                   part.def.tags.Contains(tag);
        }
    }
}