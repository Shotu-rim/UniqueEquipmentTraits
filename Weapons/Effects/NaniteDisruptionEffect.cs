using System.Collections.Generic;
using UniqueEquipmentTraits.Traits;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class NaniteDisruptionEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            if (context == null ||
                context.Victim == null ||
                context.EffectStrength <= 0f)
                return;

            NaniteDisruptionResult result =
                NaniteDisruptionUtility.TryDisrupt(
                    context.Victim,
                    context.EffectStrength);

            if (result == null || result.Parts.Count == 0)
                return;

            string attacker =
                context.Attacker != null
                    ? context.Attacker.LabelShort.ToString()
                    : "UET_Common_UnknownAttacker"
                        .Translate().ToString();

            string victim = context.Victim.LabelShort;

            List<string> details = new List<string>();

            float totalApplied = 0f;

            foreach (NaniteDisruptionPartResult part
                in result.Parts)
            {
                totalApplied += part.AppliedPercent;

                details.Add(
                    "UET_Message_NaniteDisruptionPart".Translate(
                        part.PartName,
                        part.AppliedPercent.ToString("F1"),
                        part.TotalPercent.ToString("F1"))
                        .ToString());
            }

            string targetType = result.IsMechanoid
                ? "UET_Message_NaniteDisruptionMechanical"
                    .Translate().ToString()
                : "UET_Message_NaniteDisruptionImplants"
                    .Translate().ToString();

            context.Report(
                "UET_Message_NaniteDisruption".Translate(
                    attacker,
                    victim,
                    result.Parts.Count,
                    targetType,
                    totalApplied.ToString("F1"),
                    string.Join("; ", details)));
        }
    }
}