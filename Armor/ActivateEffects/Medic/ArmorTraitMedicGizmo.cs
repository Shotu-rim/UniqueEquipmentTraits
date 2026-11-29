using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitMedicGizmo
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
                ArmorTraitMedicUtility.GetRange(quality);

            float healingPool =
                ArmorTraitMedicUtility.GetHealingPool(quality);

            string abilityLabel =
                "UET_Armor_Medic_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Medic_GizmoDesc".Translate()
                    + "\n\n" +

                    "UET_Armor_Medic_HealingPool".Translate(
                        healingPool.ToString("0"))
                    + "\n" +

                    "UET_Common_Range".Translate(
                        range.ToString("0"))
                    + "\n" +

                    "UET_Common_MaxCharges".Translate(
                        state.MaxCharges)
                    + "\n" +

                    "UET_Armor_Medic_UnusedHealing".Translate(),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Medic",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (pawn == null ||
                        pawn.Map == null ||
                        !state.HasAvailableCharge ||
                        state.IsOnCooldown)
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

                            if (targetPawn == null)
                                return;

                            if (apparel == null ||
                                apparel.Wearer != pawn ||
                                !ArmorTraitMedicUtility.CanHeal(
                                    pawn,
                                    targetPawn,
                                    quality,
                                    state))
                            {
                                return;
                            }

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                    "UET_Medic");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: UET_Medic");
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
                                ArmorTraitMedicUtility.CanHeal(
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
                    "UET_Common_AbilityOnCooldown".Translate(
                        abilityLabel));
            }

            return command;
        }
    }
}