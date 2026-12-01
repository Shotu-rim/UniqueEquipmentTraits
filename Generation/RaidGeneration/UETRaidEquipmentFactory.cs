
using RimWorld;
using System;
using Verse;
using UniqueEquipmentTraits.Utilities;

namespace UniqueEquipmentTraits.Generation.RaidGeneration
{
    /// <summary>
    /// Creates unique UET equipment from selected raid items.
    /// Rolls target quality independently of source quality,
    /// preserves material and proportional hit points,
    /// and validates generated traits.
    /// Does not modify or destroy the original item.
    /// </summary>
    internal static class UETRaidEquipmentFactory
    {
        private const float LegendaryChance = 0.05f;

        public static bool TryCreate(
            Thing original,
            out Thing converted)
        {
            converted = null;

            Thing replacement = null;

            try
            {
                if (!UETRaidEquipmentEligibility.TryGetVariant(
                    original, out ThingDef variant))
                {
                    return false;
                }

                // Preserve original material
                ThingDef stuff = original.Stuff;

                if (variant.MadeFromStuff && stuff == null)
                    return false;

                // Roll target quality
                QualityCategory targetQuality =
                    Rand.Chance(LegendaryChance)
                        ? QualityCategory.Legendary
                        : QualityCategory.Masterwork;

                // Preserve proportional hit points
                float hpFraction =
                    original.def.useHitPoints &&
                    original.MaxHitPoints > 0
                        ? (float)original.HitPoints /
                            original.MaxHitPoints
                        : 1f;

                // Initialize traits using target quality
                UETWorldConversionContext.Begin(targetQuality);

                try
                {
                    replacement = ThingMaker.MakeThing(
                        variant,
                        stuff);
                }
                finally
                {
                    UETWorldConversionContext.End();
                }

                if (replacement == null ||
                    replacement.Destroyed)
                {
                    return false;
                }

                // Reuse existing trait validation
                if (!UETWorldConversionThingFactory.HasValidTrait(
                    replacement))
                {
                    return false;
                }

                CompQuality replacementQuality =
                    replacement.TryGetComp<CompQuality>();

                if (replacementQuality == null)
                    return false;

                // Apply target quality
                replacementQuality.SetQuality(
                    targetQuality,
                    ArtGenerationContext.Outsider);

                // Ensure apparel has an art author
                if (replacement.def.IsApparel)
                {
                    UETArtAuthorUtility.EnsureRandomAuthor(
                        replacement as ThingWithComps);
                }

                // Restore proportional hit points
                if (original.def.useHitPoints &&
                    replacement.def.useHitPoints)
                {
                    replacement.HitPoints = Math.Max(
                        1,
                        Math.Min(
                            replacement.MaxHitPoints,
                            (int)Math.Round(
                                replacement.MaxHitPoints *
                                hpFraction)));
                }

                // Validate final replacement state
                if (replacement.Destroyed ||
                    replacement.holdingOwner != null ||
                    replacement.Spawned)
                {
                    return false;
                }

                converted = replacement;

                return true;
            }
            catch (Exception ex)
            {
                Log.Error(
                    "[UET RAID] Conversion failed for " +
                    (original?.def?.defName ?? "Unknown") +
                    ": " + ex);

                return false;
            }
            finally
            {
                // Clean up unsuccessful conversions
                if (converted == null &&
                    replacement != null)
                {
                    try
                    {
                        if (!replacement.Destroyed &&
                            replacement.holdingOwner == null &&
                            !replacement.Spawned)
                        {
                            replacement.Destroy();
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(
                            "[UET RAID] Factory cleanup failed: " +
                            ex);
                    }
                }
            }
        }
    }
}
