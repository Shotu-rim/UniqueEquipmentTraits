using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitShreddingGizmo
    {
        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null)
                return null;

            Apparel apparel = comp.parent as Apparel;
            Pawn pawn = apparel != null ? apparel.Wearer : null;

            ArmorTraitState state = comp.State;

            float range =
                ArmorTraitShreddingUtility.GetRange(quality);

            float bleedingMultiplier =
                ArmorTraitShreddingUtility.GetBleedingMultiplier(
                    quality);

            int cooldownTicks =
                ArmorTraitShreddingUtility.GetCooldownTicks();

            string abilityLabel =
                "UET_Armor_Shredding_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Shredding"),

                defaultDesc =
                    "UET_Armor_Shredding_Effect".Translate()
                    + "\n\n" +

                    "UET_Stat_BleedingMultiplier".Translate(
                        bleedingMultiplier.ToString("0.##"))
                    + "\n" +

                    "UET_Common_Range".Translate(
                        range.ToString("0.##"))
                    + "\n" +

                    "UET_Common_Cooldown".Translate(
                        UETTimeUtility.FormatTicks(cooldownTicks))
                    + "\n\n" +

                    "UET_Armor_Shredding_Stacking".Translate()
                    + "\n" +

                    "UET_Armor_Shredding_Duration".Translate()
            };

            command.action = delegate
            {
                if (pawn == null || state == null)
                    return;

                TargetingParameters targeting =
                    new TargetingParameters
                    {
                        canTargetPawns = true,
                        canTargetBuildings = false,
                        canTargetItems = false,
                        canTargetLocations = false,

                        validator = target =>
                        {
                            Pawn targetPawn =
                                target.Thing as Pawn;

                            return ArmorTraitShreddingUtility.CanApply(
                                pawn,
                                targetPawn,
                                quality,
                                state);
                        }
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
                            !ArmorTraitShreddingUtility.CanApply(
                                pawn,
                                targetPawn,
                                quality,
                                state))
                        {
                            return;
                        }

                        ArmorTraitDef trait =
                            DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                "UET_Shredding");

                        if (trait == null)
                        {
                            Log.Error(
                                "[UET] Missing ArmorTraitDef: UET_Shredding");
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
                            ArmorTraitShreddingUtility.CanApply(
                                pawn,
                                targetPawn,
                                quality,
                                state);
                    },

                    caster: pawn
                );
            };

            // Wearer validation
            if (pawn == null ||
                pawn.Dead ||
                pawn.Downed ||
                !pawn.Spawned)
            {
                command.Disable(
                    "UET_Common_WearerCannotActivate".Translate(
                        abilityLabel));

                return command;
            }

            // Charge validation
            if (state == null ||
                !state.HasAvailableCharge)
            {
                command.Disable(
                    "UET_Common_NoChargesAvailable".Translate());

                return command;
            }

            // Cooldown validation
            if (state.IsOnCooldown)
            {
                command.Disable(
                    "UET_Common_RemainingCooldownTime".Translate(
                        UETTimeUtility.FormatTicks(
                            state.RemainingCooldownTicks)));

                return command;
            }

            return command;
        }
    }
}