using RimWorld;
using UniqueEquipmentTraits.Core;
using UniqueEquipmentTraits.Effects;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public class ArmorTraitWorker_Shock : ArmorTraitWorker
    {
        public static float GetShockChance(
            QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Masterwork:
                    return 0.45f;

                case QualityCategory.Legendary:
                    return 0.525f;

                default:
                    return 0f;
            }
        }

        public static int GetStunTicks(
            QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Masterwork:
                    return 120;

                case QualityCategory.Legendary:
                    return 180;

                default:
                    return 0;
            }
        }

        public override bool CanActivate(
            ArmorTraitActivationContext context)
        {
            return context != null &&
                   context.Attacker != null &&
                   context.Defender != null &&
                   context.Apparel != null &&
                   context.Trait != null &&
                   UETShockUtility.CanShock(context.Attacker);
        }

        public override void OnActivated(
            ArmorTraitActivationContext context)
        {
            if (!CanActivate(context))
                return;

            QualityCategory quality;

            if (!context.Apparel.TryGetQuality(out quality))
                return;

            float chance = GetShockChance(quality);
            int stunTicks = GetStunTicks(quality);

            if (chance <= 0f || stunTicks <= 0)
                return;

            if (!Rand.Chance(chance))
                return;

            if (!UETShockUtility.ApplyShock(
                context.Attacker,
                context.Defender,
                stunTicks))
            {
                return;
            }

            string description =
                "UET_Message_ShockStun".Translate(
                    context.Defender.LabelShort,
                    context.Apparel.LabelShort,
                    context.Attacker.LabelShort,
                    UETTimeUtility.FormatTicks(stunTicks));

            UETCombatLog.Record(
                context.Trait,
                context.Defender,
                description,
                context.Attacker);
        }
    }
}