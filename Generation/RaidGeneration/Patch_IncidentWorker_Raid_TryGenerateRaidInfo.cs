
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UniqueEquipmentTraits.Generation.RaidGeneration
{
    [HarmonyPatch(
        typeof(IncidentWorker_Raid),
        nameof(IncidentWorker_Raid.TryGenerateRaidInfo))]
    internal static class Patch_IncidentWorker_Raid_TryGenerateRaidInfo
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void Postfix(
            IncidentWorker_Raid __instance,
            bool __result,
            IncidentParms parms,
            List<Pawn> pawns,
            bool debugTest)
        {
            try
            {
                if (!__result || debugTest)
                    return;

                if (!(__instance is IncidentWorker_RaidEnemy))
                    return;

                if (parms?.faction == null ||
                    Faction.OfPlayer == null)
                {
                    return;
                }

                if (!parms.faction.HostileTo(Faction.OfPlayer))
                    return;

                if (pawns == null || pawns.Count == 0)
                    return;

                // Process each pawn independently
                foreach (Pawn pawn in pawns)
                {
                    ProcessPawn(pawn);
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                    "[UET RAID] Raid processing failed: " +
                    ex);
            }
        }

        private static void ProcessPawn(Pawn pawn)
        {
            Thing selected = null;
            Thing converted = null;

            bool replaced = false;

            try
            {
                // Select at most one eligible item
                if (!UETRaidEquipmentSelector.TrySelect(
                    pawn, out selected))
                {
                    return;
                }

                // Create and validate the unique replacement
                if (!UETRaidEquipmentFactory.TryCreate(
                    selected, out converted))
                {
                    return;
                }

                if (converted == null || converted.Destroyed)
                    return;

                // Replace worn apparel
                if (selected is Apparel originalApparel &&
                    converted is Apparel replacementApparel)
                {
                    replaced =
                        UETRaidEquipmentReplacer.TryReplaceApparel(
                            pawn,
                            originalApparel,
                            replacementApparel);
                }

                // Replace primary melee weapon
                else if (
                    selected is ThingWithComps originalWeapon &&
                    converted is ThingWithComps replacementWeapon &&
                    originalWeapon.def.IsMeleeWeapon &&
                    replacementWeapon.def.IsMeleeWeapon)
                {
                    replaced =
                        UETRaidEquipmentReplacer.TryReplaceWeapon(
                            pawn,
                            originalWeapon,
                            replacementWeapon);
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                    $"[UET RAID] Pawn processing failed | " +
                    $"Pawn: {pawn?.LabelShort ?? "Unknown"} | " +
                    $"Source: {selected?.def?.defName ?? "Unknown"} | " +
                    $"{ex}");
            }
            finally
            {
                if (!replaced)
                {
                    CleanupReplacement(converted);
                }
            }
        }

        private static void CleanupReplacement(Thing replacement)
        {
            if (replacement == null)
                return;

            try
            {
                // Never destroy equipped, held or spawned items
                if (replacement.Destroyed ||
                    replacement.holdingOwner != null ||
                    replacement.Spawned)
                {
                    return;
                }

                replacement.Destroy();
            }
            catch (Exception ex)
            {
                Log.Error(
                    "[UET RAID] Replacement cleanup failed: " +
                    ex);
            }
        }
    }
}
