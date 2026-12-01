
using System;
using RimWorld;
using Verse;

namespace UniqueEquipmentTraits.Generation.RaidGeneration
{
    /// <summary>
    /// Replaces raid equipment with unique UET variants.
    /// Preserves the original until successful replacement
    /// and attempts rollback if the operation fails.
    /// </summary>
    internal static class UETRaidEquipmentReplacer
    {
        public static bool TryReplaceApparel(
            Pawn pawn,
            Apparel original,
            Apparel replacement)
        {
            if (pawn == null ||
                pawn.Dead ||
                pawn.apparel == null ||
                original == null ||
                replacement == null ||
                original == replacement ||
                original.Destroyed ||
                replacement.Destroyed)
            {
                return false;
            }

            Pawn_ApparelTracker tracker = pawn.apparel;

            if (!tracker.Contains(original))
                return false;

            if (replacement.holdingOwner != null ||
                replacement.Spawned)
            {
                return false;
            }

            // Do not replace biocoded apparel
            if (CompBiocodable.IsBiocoded(original) ||
                CompBiocodable.IsBiocoded(replacement))
            {
                return false;
            }

            bool wasLocked = tracker.IsLocked(original);
            bool mutationStarted = false;

            try
            {
                // Validate required body parts
                if (!ApparelUtility.HasPartsToWear(
                    pawn, replacement.def))
                {
                    return false;
                }

                // Validate apparel restrictions
                if (!replacement.PawnCanWear(
                    pawn, ignoreGender: true))
                {
                    return false;
                }

                // Prevent removal of unrelated apparel
                foreach (Apparel worn in tracker.WornApparel)
                {
                    if (worn == original)
                        continue;

                    if (!ApparelUtility.CanWearTogether(
                        replacement.def,
                        worn.def,
                        pawn.RaceProps.body))
                    {
                        return false;
                    }
                }

                // Begin equipment mutation
                mutationStarted = true;

                // Remove original without destroying it
                tracker.Remove(original);

                if (tracker.Contains(original) ||
                    original.Destroyed ||
                    original.holdingOwner != null ||
                    original.Spawned)
                {
                    return false;
                }

                // Verify remaining apparel compatibility
                if (!tracker.CanWearWithoutDroppingAnything(
                    replacement.def))
                {
                    return false;
                }

                // Equip unique replacement
                tracker.Wear(
                    replacement,
                    dropReplacedApparel: false,
                    locked: wasLocked);

                // Verify successful replacement
                if (!tracker.Contains(replacement) ||
                    replacement.Wearer != pawn ||
                    replacement.Destroyed)
                {
                    return false;
                }

                // Verify original ownership before commit
                if (original.Destroyed ||
                    original.holdingOwner != null ||
                    original.Spawned)
                {
                    return false;
                }

                // Commit replacement
                original.Destroy();

                return original.Destroyed;
            }
            catch (Exception ex)
            {
                Log.Error(
                    "[UET RAID] Apparel replacement failed: " +
                    ex);

                return false;
            }
            finally
            {
                // Roll back only after equipment mutation
                if (mutationStarted && !original.Destroyed)
                {
                    try
                    {
                        if (tracker.Contains(replacement))
                        {
                            tracker.Remove(replacement);
                        }

                        if (!tracker.Contains(replacement) &&
                            tracker.IsLocked(replacement))
                        {
                            tracker.Unlock(replacement);
                        }

                        if (!tracker.Contains(original) &&
                            original.holdingOwner == null &&
                            !original.Spawned &&
                            tracker.CanWearWithoutDroppingAnything(
                                original.def))
                        {
                            tracker.Wear(
                                original,
                                dropReplacedApparel: false,
                                locked: wasLocked);
                        }

                        if (tracker.Contains(original) &&
                            original.Wearer == pawn &&
                            !tracker.Contains(replacement))
                        {
                            if (wasLocked &&
                                !tracker.IsLocked(original))
                            {
                                tracker.Lock(original);
                            }
                        }
                        else
                        {
                            Log.Error(
                                "[UET RAID] Apparel rollback failed for " +
                                pawn.LabelShort);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(
                            "[UET RAID] Apparel rollback exception: " +
                            ex);
                    }
                }
            }
        }

        public static bool TryReplaceWeapon(
            Pawn pawn,
            ThingWithComps original,
            ThingWithComps replacement)
        {
            if (pawn == null ||
                pawn.Dead ||
                pawn.equipment == null ||
                pawn.mindState == null ||
                original == null ||
                replacement == null ||
                original == replacement ||
                original.Destroyed ||
                replacement.Destroyed)
            {
                return false;
            }

            Pawn_EquipmentTracker tracker = pawn.equipment;

            // Validate melee weapons
            if (!original.def.IsMeleeWeapon ||
                !replacement.def.IsMeleeWeapon)
            {
                return false;
            }

            // Validate equipment type
            if (original.def.equipmentType != EquipmentType.Primary ||
                replacement.def.equipmentType != EquipmentType.Primary)
            {
                return false;
            }

            // Both weapons must have an equippable component
            if (original.TryGetComp<CompEquippable>() == null ||
                replacement.TryGetComp<CompEquippable>() == null)
            {
                return false;
            }

            // Replace only the current primary weapon
            if (!tracker.Contains(original) ||
                tracker.Primary != original)
            {
                return false;
            }

            // Replacement must not belong to another holder
            if (replacement.holdingOwner != null ||
                replacement.Spawned)
            {
                return false;
            }

            // Do not replace bonded or persona weapons
            if (tracker.bondedWeapon == original ||
                original.TryGetComp<CompBladelinkWeapon>() != null ||
                replacement.TryGetComp<CompBladelinkWeapon>() != null)
            {
                return false;
            }

            // Do not replace biocoded weapons
            if (CompBiocodable.IsBiocoded(original) ||
                CompBiocodable.IsBiocoded(replacement))
            {
                return false;
            }

            // Preserve the previous dropped weapon reference
            var previousDroppedWeapon =
                pawn.mindState.droppedWeapon;

            try
            {
                // Remove original without destroying it
                tracker.Remove(original);

                if (tracker.Contains(original) ||
                    tracker.Primary != null ||
                    original.Destroyed ||
                    original.holdingOwner != null ||
                    original.Spawned)
                {
                    return false;
                }

                // Equip unique replacement
                tracker.AddEquipment(replacement);

                // Verify successful replacement
                if (!tracker.Contains(replacement) ||
                    tracker.Primary != replacement ||
                    replacement.Destroyed)
                {
                    return false;
                }

                // Verify original ownership before commit
                if (original.Destroyed ||
                    original.holdingOwner != null ||
                    original.Spawned)
                {
                    return false;
                }

                // Commit replacement
                original.Destroy();

                return original.Destroyed;
            }
            catch (Exception ex)
            {
                Log.Error(
                    "[UET RAID] Weapon replacement failed: " +
                    ex);

                return false;
            }
            finally
            {
                // Restore original if replacement failed
                if (!original.Destroyed)
                {
                    try
                    {
                        if (tracker.Contains(replacement))
                        {
                            tracker.Remove(replacement);
                        }

                        if (!tracker.Contains(original) &&
                            tracker.Primary == null &&
                            original.holdingOwner == null &&
                            !original.Spawned)
                        {
                            tracker.AddEquipment(original);
                        }

                        if (tracker.Contains(original) &&
                            tracker.Primary == original &&
                            !tracker.Contains(replacement))
                        {
                            pawn.mindState.droppedWeapon =
                                previousDroppedWeapon;
                        }
                        else
                        {
                            Log.Error(
                                "[UET RAID] Weapon rollback failed for " +
                                pawn.LabelShort);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(
                            "[UET RAID] Weapon rollback exception: " +
                            ex);
                    }
                }
            }
        }
    }
}
