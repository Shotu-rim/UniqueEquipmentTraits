using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitTechnomancerGizmo
    {
        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null ||
                comp.parent == null ||
                comp.State == null)
            {
                return null;
            }

            Apparel apparel = comp.parent as Apparel;

            if (apparel == null)
                return null;

            Pawn caster = apparel.Wearer;

            if (caster == null ||
                caster.Map == null ||
                caster.Dead)
            {
                return null;
            }

            ArmorTraitState state = comp.State;

            float radius =
                ArmorTraitTechnomancerUtility.GetRadius(
                    quality);

            float bonus =
                ArmorTraitTechnomancerUtility.GetCapacityBonus(
                    quality);

            int durationTicks =
                ArmorTraitTechnomancerUtility.GetDurationTicks(
                    quality);

            int cooldownTicks =
                ArmorTraitTechnomancerUtility.GetCooldownTicks();

            string abilityLabel =
                "UET_Armor_Technomancer_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_Technomancer_GizmoDesc".Translate()
                    + "\n\n" +

                    "UET_Stat_CapacityBonus".Translate(
                        (bonus * 100f).ToString("0.##"))
                    + "\n" +

                    "UET_Common_EffectRadius".Translate(
                        radius.ToString("0.#"))
                    + "\n" +

                    "UET_Common_Duration".Translate(
                        UETTimeUtility.FormatTicks(durationTicks))
                    + "\n" +

                    "UET_Common_Cooldown".Translate(
                        UETTimeUtility.FormatTicks(cooldownTicks))
                    + "\n" +

                    "UET_Common_CurrentCharges".Translate(
                        state.Charges,
                        state.MaxCharges),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_Technomancer",
                    false),

                action = delegate
                {
                    if (apparel.Wearer != caster)
                        return;

                    if (!ArmorTraitTechnomancerUtility.CanActivate(
                        caster,
                        quality,
                        state))
                    {
                        return;
                    }

                    ArmorTraitDef trait =
                        DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                            "UET_Technomancer");

                    if (trait == null)
                    {
                        Log.Error(
                            "[UET] Missing ArmorTraitDef: UET_Technomancer");
                        return;
                    }

                    ArmorTraitCastUtility.TryStartCast(
                        caster,
                        apparel,
                        trait);
                }
            };

            if (state.MaxCharges <= 0)
            {
                command.Disable(
                    "UET_Common_NoChargesConfigured".Translate());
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
            else if (!ArmorTraitTechnomancerUtility.CanActivate(
                caster,
                quality,
                state))
            {
                command.Disable(
                    "UET_Common_CannotActivate".Translate(
                        abilityLabel));
            }

            return command;
        }
    }
}