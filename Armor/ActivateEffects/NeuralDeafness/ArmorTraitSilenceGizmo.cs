using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitSilenceGizmo
    {
        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null ||
                comp.State == null ||
                quality != QualityCategory.Legendary)
            {
                return null;
            }

            ArmorTraitState state = comp.State;
            Apparel apparel = comp.parent as Apparel;

            Pawn caster = apparel != null
                ? apparel.Wearer
                : null;

            float range =
                ArmorTraitSilenceUtility.GetRange();

            string abilityLabel =
                "UET_Armor_Silence_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Silence_Effect".Translate()
                    + "\n\n" +

                    "UET_Common_Range".Translate(
                        range.ToString("0"))
                    + "\n" +

                    "UET_Common_Duration".Translate(
                        UETTimeUtility.FormatTicks(
                            ArmorTraitSilenceUtility.GetDurationTicks()))
                    + "\n" +

                    "UET_Common_CurrentCharges".Translate(
                        state.Charges,
                        state.MaxCharges),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Silence",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (caster == null ||
                        caster.Dead ||
                        caster.Downed ||
                        !caster.Spawned ||
                        caster.Map == null ||
                        apparel.Wearer != caster ||
                        !state.HasAvailableCharge)
                    {
                        return;
                    }

                    TargetingParameters targeting =
                        new TargetingParameters
                        {
                            canTargetPawns = true,
                            canTargetBuildings = false,
                            canTargetItems = false,
                            canTargetLocations = false
                        };

                    Find.Targeter.BeginTargeting(
                        targeting,

                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn =
                                target.Thing as Pawn;

                            if (!ArmorTraitSilenceUtility.CanActivate(
                                caster,
                                targetPawn,
                                quality,
                                state))
                            {
                                return;
                            }

                            if (apparel.Wearer != caster)
                                return;

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>
                                    .GetNamedSilentFail(
                                        "UET_NeuralDeafness");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: " +
                                    "UET_NeuralDeafness");
                                return;
                            }

                            ArmorTraitCastUtility.TryStartTargetedCast(
                                caster,
                                apparel,
                                trait,
                                targetPawn);
                        },

                        delegate (LocalTargetInfo target)
                        {
                            if (caster != null && caster.Spawned)
                            {
                                GenDraw.DrawRadiusRing(
                                    caster.Position,
                                    range);

                                ArmorTraitTargetingUtility.DrawHoveredTarget();
                            }
                        },

                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn =
                                target.Thing as Pawn;

                            return apparel.Wearer == caster &&
                                ArmorTraitSilenceUtility.CanActivate(
                                    caster,
                                    targetPawn,
                                    quality,
                                    state);
                        },

                        caster: caster);
                }
            };

            if (caster == null ||
                caster.Dead ||
                caster.Downed ||
                !caster.Spawned)
            {
                command.Disable(
                    "UET_Common_WearerCannotActivate".Translate(
                        abilityLabel));
            }
            else if (state.MaxCharges <= 0)
            {
                command.Disable(
                    "UET_Common_NoChargesConfigured".Translate());
            }
            else if (!state.HasAvailableCharge)
            {
                command.Disable(
                    "UET_Common_NoChargesAvailable".Translate());
            }

            return command;
        }
    }
}