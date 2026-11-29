using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class NeurotoxicEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            if (context == null ||
                context.Victim == null ||
                context.EffectStrength <= 0f)
            {
                return;
            }

            int affectedCapacities;
            float appliedWeakening;

            NeurotoxicUtility.ApplyNeurotoxic(
                context.Victim,
                context.EffectStrength,
                out affectedCapacities,
                out appliedWeakening);

            // No toxic if impossible
            if (affectedCapacities <= 0 ||
                appliedWeakening <= 0f)
            {
                return;
            }

            string attacker =
                context.Attacker != null
                    ? context.Attacker.LabelShort.ToString()
                    : "UET_Common_UnknownAttacker"
                        .Translate().ToString();

            string victim = context.Victim.LabelShort;

            float appliedPercent =
                appliedWeakening * 100f;

            string messageKey =
                affectedCapacities == 1
                    ? "UET_Message_NeurotoxicSingle"
                    : "UET_Message_NeurotoxicMultiple";

            context.Report(
                messageKey.Translate(
                    attacker,
                    victim,
                    affectedCapacities,
                    appliedPercent.ToString("F1")));
        }
    }
}