using RimWorld;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public class StatPart_Mindweave : StatPart
    {
        public override void TransformValue(
            StatRequest req,
            ref float val)
        {
            if (!ModsConfig.RoyaltyActive)
                return;

            Pawn pawn = req.Thing as Pawn;

            if (pawn == null)
                return;

            float bonus =
                ArmorTraitMeditationUtility
                    .GetMeditationBonus(pawn);

            if (bonus > 0f)
                val *= 1f + bonus;
        }

        public override string ExplanationPart(
            StatRequest req)
        {
            if (!ModsConfig.RoyaltyActive)
                return null;

            Pawn pawn = req.Thing as Pawn;

            if (pawn == null)
                return null;

            float bonus =
                ArmorTraitMeditationUtility
                    .GetMeditationBonus(pawn);

            if (bonus <= 0f)
                return null;

            return "UET_Stat_ExplanationBonus".Translate(
                "UET_Armor_Mindweave_Label".Translate(),
                (bonus * 100f).ToString("0.##"));
        }
    }
}