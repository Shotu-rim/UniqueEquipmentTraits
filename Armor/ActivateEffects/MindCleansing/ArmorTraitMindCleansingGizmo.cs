using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public static class ArmorTraitMindCleansingGizmo
    {
        public static Gizmo Create(
            CompArmorTraits comp,
            QualityCategory quality)
        {
            if (comp == null || comp.State == null)
                return null;

            ArmorTraitState state = comp.State;

            int paralysisTicks =
                ArmorTraitMindCleansingUtility.GetParalysisTicks(quality);

            int cooldownTicks =
                ArmorTraitMindCleansingUtility.GetCooldownTicks(quality);

            string abilityLabel =
                "UET_Armor_MindCleansing_Ability".Translate();

            Command_Action command = new Command_Action
            {
                defaultLabel = abilityLabel,

                defaultDesc =
                    "UET_Armor_MindCleansing_Effect".Translate()
                    + "\n" +

                    "UET_Armor_MindCleansing_Paralysis".Translate()
                    + "\n\n" +

                    "UET_Armor_MindCleansing_ParalysisTime".Translate(
                        UETTimeUtility.FormatTicks(paralysisTicks))
                    + "\n" +

                    "UET_Common_Cooldown".Translate(
                        UETTimeUtility.FormatTicks(cooldownTicks)),

                icon = ContentFinder<Texture2D>.Get(
                    "UI/Commands/UET_MindCleansing",
                    false) ?? BaseContent.BadTex,

                action = delegate
                {
                    Apparel apparel = comp.parent as Apparel;

                    Pawn wearer = apparel != null
                        ? apparel.Wearer
                        : null;

                    if (wearer == null)
                        return;

                    if (apparel.Wearer != wearer ||
                        wearer.Dead ||
                        wearer.Downed ||
                        wearer.psychicEntropy == null ||
                        wearer.psychicEntropy.EntropyValue <= 0f ||
                        state.IsEffectActive ||
                        state.IsOnCooldown)
                    {
                        return;
                    }

                    ArmorTraitDef trait =
                        DefDatabase<ArmorTraitDef>.GetNamedSilentFail(
                            "UET_MindCleansing");

                    if (trait == null)
                    {
                        Log.Error(
                            "[UET] Missing ArmorTraitDef: UET_MindCleansing");
                        return;
                    }

                    ArmorTraitCastUtility.TryStartCast(
                        wearer,
                        apparel,
                        trait);
                }
            };

            Apparel wornApparel = comp.parent as Apparel;

            Pawn pawn = wornApparel != null
                ? wornApparel.Wearer
                : null;

            if (state.IsEffectActive)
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
            else if (pawn == null ||
                     pawn.Dead ||
                     pawn.Downed ||
                     pawn.psychicEntropy == null)
            {
                command.Disable(
                    "UET_Common_WearerCannotActivate".Translate(
                        abilityLabel));
            }
            else if (pawn.psychicEntropy.EntropyValue <= 0f)
            {
                command.Disable(
                    "UET_Armor_MindCleansing_NoNeuralHeat".Translate());
            }

            return command;
        }
    }
}