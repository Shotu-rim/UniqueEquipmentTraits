using UniqueEquipmentTraits.Traits;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class BloodseekerEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            if (context == null)
                return;

            float healed = BloodseekerUtility.TryHeal(
                context.Attacker,
                context.Victim,
                context.Equipment,
                context.BleedingBeforeAttack);

            if (healed > 0f)
            {
                context.Report(
                    "UET_Message_BloodseekerHeal".Translate(
                        context.Attacker.LabelShort,
                        context.Victim.LabelShort,
                        healed.ToString("F2")));
            }
        }
    }
}