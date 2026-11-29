using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitSystemshockGizmo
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
                ArmorTraitSystemshockUtility.GetRange(quality);

            float radius =
                ArmorTraitSystemshockUtility.GetRadius(quality);

            int cooldownTicks =
                ArmorTraitSystemshockUtility.GetCooldownTicks(quality);

            int goodwillPenalty =
                ArmorTraitSystemshockUtility.GetGoodwillPenalty(quality);

            string abilityLabel =
                "UET_Armor_Systemshock_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Systemshock_GizmoDesc".Translate()
                    + "\n\n" +

                    "UET_Armor_Systemshock_Radius".Translate(
                        radius.ToString("0"))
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
                        UETTimeUtility.FormatTicks(cooldownTicks))
                    + "\n" +

                    "UET_Common_GoodwillPenaltyPerFaction".Translate(
                        goodwillPenalty)
                    + "\n\n" +

                    "UET_Armor_Systemshock_FriendlyFire".Translate()
                    + "\n" +

                    "UET_Armor_Systemshock_WallBlock".Translate()
                    + "\n" +

                    "UET_Armor_Systemshock_Goodwill".Translate(),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Systemshock",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (apparel == null ||
                        apparel.Wearer != pawn ||
                        pawn == null ||
                        pawn.Map == null ||
                        state.IsOnCooldown ||
                        state.IsEffectActive ||
                        !state.HasAvailableCharge)
                    {
                        return;
                    }

                    TargetingParameters targeting =
                        new TargetingParameters
                        {
                            canTargetLocations = true,
                            canTargetPawns = true,
                            canTargetBuildings = true,
                            canTargetItems = true
                        };

                    Find.Targeter.BeginTargeting(
                        targeting,

                        // Activation
                        delegate (LocalTargetInfo target)
                        {
                            if (apparel.Wearer != pawn ||
                                !ArmorTraitSystemshockUtility.CanActivate(
                                    pawn,
                                    target.Cell,
                                    quality,
                                    state))
                            {
                                return;
                            }

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                    "UET_Systemshock");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: UET_Systemshock");
                                return;
                            }

                            ArmorTraitCastUtility.TryStartTargetedCast(
                                pawn,
                                apparel,
                                trait,
                                target.Cell);
                        },

                        // Range and blast radius indicators
                        delegate (LocalTargetInfo target)
                        {
                            if (pawn != null && pawn.Spawned)
                            {
                                GenDraw.DrawRadiusRing(
                                    pawn.Position,
                                    range);
                            }

                            if (target.IsValid &&
                                pawn != null &&
                                pawn.Map != null &&
                                target.Cell.InBounds(pawn.Map))
                            {
                                GenDraw.DrawRadiusRing(
                                    target.Cell,
                                    radius);
                            }
                        },

                        // Target validation
                        delegate (LocalTargetInfo target)
                        {
                            return ArmorTraitSystemshockUtility.CanActivate(
                                pawn,
                                target.Cell,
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
            else if (state.IsEffectActive)
            {
                command.Disable(
                    "UET_Common_AbilityActive".Translate(
                        abilityLabel));
            }

            return command;
        }
    }
}