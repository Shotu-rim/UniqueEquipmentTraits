using RimWorld;
using UniqueEquipmentTraits.Core;
using UniqueEquipmentTraits.Effects;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public class ArmorTraitWorker_Riposte : ArmorTraitWorker
    {
        public static float GetDisarmChance(
            QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Masterwork:
                    return 0.30f;

                case QualityCategory.Legendary:
                    return 0.40f;

                default:
                    return 0f;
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
                   !context.Attacker.Dead &&
                   context.Attacker.Spawned;
        }

        public override void OnActivated(
            ArmorTraitActivationContext context)
        {
            if (!CanActivate(context))
                return;

            QualityCategory quality;

            if (!context.Apparel.TryGetQuality(out quality))
                return;

            float chance = GetDisarmChance(quality);

            if (chance <= 0f)
                return;

            if (!Rand.Chance(chance))
                return;

            ThingWithComps dropped;

            if (!UETDisarmUtility.TryDisarm(
                context.Attacker,
                out dropped))
            {
                return;
            }

            string description =
                "UET_Message_RiposteDisarm".Translate(
                    context.Defender.LabelShort,
                    context.Apparel.LabelShort,
                    context.Attacker.LabelShort,
                    dropped.LabelShort);

            UETCombatLog.Record(
                context.Trait,
                context.Defender,
                description,
                context.Attacker);
        }
    }
}