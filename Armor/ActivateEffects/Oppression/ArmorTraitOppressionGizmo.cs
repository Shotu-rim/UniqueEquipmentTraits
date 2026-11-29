using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitOppressionGizmo
    {
        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null || comp.State == null)
                return null;

            ArmorTraitState state = comp.State;

            Apparel apparel = comp.parent as Apparel;

            Pawn pawn = apparel != null
                ? apparel.Wearer
                : null;

            float range =
                ArmorTraitOppressionUtility.GetRange(
                    quality);

            int durationTicks =
                ArmorTraitOppressionUtility.GetDurationTicks(
                    quality);

            float baseSlowdown =
                ArmorTraitOppressionUtility.GetBaseSlowdown(
                    quality);

            string abilityLabel =
                "UET_Armor_Oppression_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Oppression_Effect".Translate()
                    + "\n\n" +

                    "UET_Armor_Oppression_BaseSlowdown".Translate(
                        (baseSlowdown * 100f).ToString("0.#"))
                    + "\n" +

                    "UET_Common_Duration".Translate(
                        UETTimeUtility.FormatTicks(durationTicks))
                    + "\n" +

                    "UET_Common_Range".Translate(
                        range.ToString("0"))
                    + "\n" +

                    "UET_Common_CurrentCharges".Translate(
                        state.Charges,
                        state.MaxCharges)
                    + "\n" +

                    "UET_Common_ChargeRegenTime".Translate(
                        UETTimeUtility.FormatTicks(
                            ArmorTraitState.GetChargeRegenTicks(
                                quality)))
                    + "\n" +

                    "UET_Common_Cooldown".Translate(
                        UETTimeUtility.FormatTicks(
                            ArmorTraitOppressionUtility
                                .GetCooldownTicks()))
                    + "\n\n" +

                    "UET_Armor_Oppression_Effectiveness".Translate(),

                // Temporary icon until we create
                // the dedicated Oppression artwork.
                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Oppression",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (pawn == null ||
                        pawn.Map == null ||
                        state.IsOnCooldown ||
                        !state.HasAvailableCharge)
                    {
                        return;
                    }

                    TargetingParameters targeting =
                        new TargetingParameters
                        {
                            canTargetLocations = false,
                            canTargetPawns = true,
                            canTargetBuildings = false,
                            canTargetItems = false
                        };

                    Find.Targeter.BeginTargeting(
                        targeting,

                        // Activation
                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn =
                                target.Thing as Pawn;

                            if (targetPawn == null ||
                                apparel.Wearer != pawn)
                            {
                                return;
                            }

                            if (!ArmorTraitOppressionUtility.CanActivate(
                                pawn,
                                targetPawn,
                                quality,
                                state))
                            {
                                return;
                            }

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                    "UET_Oppression");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: UET_Oppression");
                                return;
                            }

                            ArmorTraitCastUtility.TryStartTargetedCast(
                                pawn,
                                apparel,
                                trait,
                                targetPawn);
                        },

                        // Range indicator
                        delegate (LocalTargetInfo target)
                        {
                            if (pawn != null && pawn.Spawned)
                            {
                                GenDraw.DrawRadiusRing(
                                    pawn.Position,
                                    range);

                                ArmorTraitTargetingUtility.DrawHoveredTarget();
                            }
                        },

                        // Target validation
                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn =
                                target.Thing as Pawn;

                            return targetPawn != null &&
                                ArmorTraitOppressionUtility.CanActivate(
                                    pawn,
                                    targetPawn,
                                    quality,
                                    state);
                        },

                        caster: pawn
                    );
                }
            };

            if (pawn == null ||
                pawn.Dead ||
                pawn.Downed ||
                !pawn.Spawned)
            {
                command.Disable(
                    "UET_Common_WearerCannotActivate".Translate(
                        abilityLabel));
            }
            else if (!state.HasAvailableCharge)
            {
                command.Disable(
                    "UET_Common_NoChargesAvailable".Translate());
            }
            else if (state.IsOnCooldown)
            {
                command.Disable(
                    "UET_Common_RemainingCooldownTime".Translate(
                        UETTimeUtility.FormatTicks(
                            state.RemainingCooldownTicks)));
            }

            return command;
        }
    }
}