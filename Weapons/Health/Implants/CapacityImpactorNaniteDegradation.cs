using System.Collections.Generic;
using System.Text;
using Verse;

namespace UniqueEquipmentTraits.Implants
{
    /// <summary>
    /// Provides a consolidated capacity impact description for nanite
    /// degradation affecting multiple body parts.
    /// Displays each affected body part and its accumulated degradation
    /// percentage in the pawn's health and capacity information.
    /// </summary>
    public class CapacityImpactorNaniteDegradation
        : PawnCapacityUtility.CapacityImpactorHediff
    {
        public readonly List<Hediff> degradations =
            new List<Hediff>();

        public override string Readable(Pawn pawn)
        {
            StringBuilder text = new StringBuilder();

            text.Append(
                "UET_Weapon_NaniteDisruptor_Degradation"
                    .Translate().ToString());

            foreach (Hediff degradation in degradations)
            {
                if (degradation == null)
                    continue;

                HediffComp_NaniteDamage comp =
                    degradation.TryGetComp<HediffComp_NaniteDamage>();

                float damage = comp != null
                    ? comp.AccumulatedDamage
                    : degradation.Severity;

                string partName = degradation.Part != null
                    ? degradation.Part.LabelCap.ToString()
                    : "UET_Common_UnknownBodyPart".Translate().ToString();

                text.Append("\n    ");

                text.Append(
                    "UET_Stat_ExplanationPenalty".Translate(
                        partName,
                        (damage * 100f).ToString("0.#"))
                    .ToString());
            }

            return text.ToString();
        }
    }
}