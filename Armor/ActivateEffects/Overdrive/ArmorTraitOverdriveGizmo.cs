using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitOverdriveGizmo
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

            float speedBonus =
                ArmorTraitOverdriveUtility.GetSpeedBonus(
                    quality);

            float penalty =
                ArmorTraitOverdriveUtility.GetExhaustedPenalty(
                    quality);

            int duration =
                ArmorTraitOverdriveUtility.GetDurationTicks(
                    quality);

            int exhaustion =
                ArmorTraitOverdriveUtility.GetExhaustedTicks(
                    quality);

            string abilityLabel =
                "UET_Armor_Overdrive_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Overdrive_GizmoDesc".Translate()
                    + "\n\n" +

                    "UET_Stat_MovementAndAttackSpeed".Translate(
                        (speedBonus * 100f).ToString("0.#"))
                    + "\n" +

                    "UET_Common_Duration".Translate(
                        UETTimeUtility.FormatTicks(duration))
                    + "\n\n" +

                    "UET_Common_Aftereffect".Translate(
                        "UET_Armor_Overdrive_Aftereffect".Translate())
                    + "\n" +

                    "UET_Stat_MovingPenalty".Translate(
                        (penalty * 100f).ToString("0.#"))
                    + "\n" +

                    "UET_Stat_ManipulationPenalty".Translate(
                        (penalty * 100f).ToString("0.#"))
                    + "\n" +

                    "UET_Common_Duration".Translate(
                        UETTimeUtility.FormatTicks(exhaustion))
                    + "\n\n" +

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
                            ArmorTraitOverdriveUtility
                                .GetCooldownTicks()))
                    + "\n\n" +

                    "UET_Armor_Overdrive_Restrictions".Translate(),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Overdrive",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    if (apparel == null ||
                        apparel.Wearer != pawn ||
                        !ArmorTraitOverdriveUtility.CanActivate(
                            pawn,
                            quality,
                            state))
                    {
                        return;
                    }

                    ArmorTraitDef trait =
                        DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                            "UET_Overdrive");

                    if (trait == null)
                    {
                        Log.Error(
                            "[UET] Missing ArmorTraitDef: UET_Overdrive");
                        return;
                    }

                    ArmorTraitCastUtility.TryStartCast(
                        pawn,
                        apparel,
                        trait);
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
            else if (
                ArmorTraitOverdriveUtility.HasBlockingHediff(pawn))
            {
                command.Disable(
                    "UET_Armor_Overdrive_BlockedByHediff".Translate());
            }
            else if (state.IsEffectActive)
            {
                command.Disable(
                    "UET_Common_AbilityActive".Translate(
                        abilityLabel));
            }
            else if (state.IsOnCooldown)
            {
                command.Disable(
                    "UET_Common_RemainingCooldownTime".Translate(
                        UETTimeUtility.FormatTicks(
                            state.RemainingCooldownTicks)));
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