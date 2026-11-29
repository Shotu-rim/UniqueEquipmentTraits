using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitBerserkGizmo
    {
        private static float Range =>
            ArmorTraitBerserkUtility.GetRange();

        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null || comp.State == null)
                return null;

            ArmorTraitState state = comp.State;

            int baseDurationTicks =
                ArmorTraitBerserkUtility.GetDurationTicks(
                    quality,
                    1f);

            // Confirmed vanilla Royalty Berserk icon.
            Texture2D icon =
                ContentFinder<Texture2D>.Get(
                    "UI/Abilities/Berserk",
                    false);

            if (icon == null)
                icon = BaseContent.BadTex;

            Command_Action command = new Command_Action
            {
                defaultLabel =
                    "UET_Armor_Berserk_Ability".Translate(),

                icon = icon,

                defaultDesc =
                    "UET_Armor_Berserk_Effect".Translate()
                    + "\n\n" +

                    "UET_Armor_Berserk_BaseTime".Translate(
                        UETTimeUtility.FormatTicks(
                            baseDurationTicks))
                    + "\n" +

                    "UET_Armor_Berserk_Scaling".Translate(200)
                    + "\n" +

                    "UET_Common_Range".Translate(
                        Range.ToString("0.#"))
                    + "\n" +

                    "UET_Common_CurrentCharges".Translate(
                        state.Charges,
                        state.MaxCharges),

                action = delegate
                {
                    Apparel apparel = comp.parent as Apparel;

                    Pawn caster =
                        apparel != null ? apparel.Wearer : null;

                    if (caster == null ||
                        caster.Dead ||
                        !caster.Spawned ||
                        state.Charges <= 0)
                    {
                        return;
                    }

                    TargetingParameters targetParams =
                        new TargetingParameters
                        {
                            canTargetPawns = true,
                            canTargetBuildings = false,
                            canTargetItems = false,
                            canTargetLocations = false,
                            canTargetSelf = true,
                            canTargetAnimals = true
                        };

                    Find.Targeter.BeginTargeting(
                        targetParams,
                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn = target.Pawn;

                            if (apparel.Wearer != caster ||
                                !caster.Spawned ||
                                targetPawn == null ||
                                !caster.Position.InHorDistOf(
                                    targetPawn.Position,
                                    Range))
                            {
                                return;
                            }

                            if (!ArmorTraitBerserkUtility.CanTarget(
                                    caster,
                                    targetPawn,
                                    state))
                            {
                                return;
                            }

                            ArmorTraitDef trait =
                                DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                                    "UET_Berserk");

                            if (trait == null)
                            {
                                Log.Error(
                                    "[UET] Missing ArmorTraitDef: UET_Berserk");
                                return;
                            }

                            ArmorTraitCastUtility.TryStartTargetedCast(
                                caster,
                                apparel,
                                trait,
                                targetPawn);
                        },
                        delegate
                        {
                            if (caster.Spawned &&
                                apparel.Wearer == caster)
                            {
                                GenDraw.DrawRadiusRing(
                                    caster.Position,
                                    Range);

                                ArmorTraitTargetingUtility.DrawHoveredTarget();
                            }
                        },
                        delegate (LocalTargetInfo target)
                        {
                            Pawn targetPawn = target.Pawn;

                            return apparel.Wearer == caster &&
                                   caster.Spawned &&
                                   targetPawn != null &&
                                   caster.Position.InHorDistOf(
                                       targetPawn.Position,
                                       Range) &&
                                   ArmorTraitBerserkUtility.CanTarget(
                                       caster,
                                       targetPawn,
                                       state);
                        },
                        caster);
                }
            };

            if (state.Charges <= 0)
            {
                command.Disable(
                    "UET_Common_NoChargesAvailable".Translate());
            }

            return command;
        }
    }
}