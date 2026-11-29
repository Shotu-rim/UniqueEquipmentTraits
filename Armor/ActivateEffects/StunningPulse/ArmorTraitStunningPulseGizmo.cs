using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitStunningPulseGizmo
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
                ArmorTraitStunningPulseUtility.GetRange();

            int stunTicks =
                ArmorTraitStunningPulseUtility.GetStunTicks(
                    quality);

            string abilityLabel =
                "UET_Armor_StunningPulse_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_StunningPulse_Effect".Translate()
                    + "\n\n" +

                    "UET_Stat_StunTime".Translate(
                        UETTimeUtility.FormatTicks(stunTicks))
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
                            ArmorTraitStunningPulseUtility
                                .GetCooldownTicks()))
                    + "\n" +

                    "UET_Armor_StunningPulse_AdaptationTime".Translate(
                        UETTimeUtility.FormatTicks(
                            ArmorTraitStunningPulseUtility
                                .GetAdaptationTicks())),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Abilities/Stun",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (pawn == null ||
                        pawn.Map == null ||
                        state.IsOnCooldown ||
                        !state.HasAvailableCharge)
                        return;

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
                                return;

                            if (!ArmorTraitStunningPulseUtility.CanActivate(
                                pawn,
                                targetPawn,
                                quality,
                                state))
                            {
                                return;
                            }

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                    "UET_StunningPulse");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: UET_StunningPulse");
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
                                ArmorTraitStunningPulseUtility.CanActivate(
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