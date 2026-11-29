using UniqueEquipmentTraits.Core;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class DisarmingEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            ThingWithComps dropped;

            if (!UETDisarmUtility.TryDisarm(
                context.Victim,
                out dropped))
            {
                return;
            }

            context.Report(
                "UET_Message_DisarmingDisarm".Translate(
                    context.Attacker.LabelShort,
                    context.Victim.LabelShort,
                    dropped.LabelShort));
        }
    }
}