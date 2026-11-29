using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class ToxicEffect : UETEffect
    {
        // Toxic counter
        private const float ToxicCoefficient = 0.015f;

        public override void Apply(UETEffectContext context)
        {
            if (context == null ||
                context.Attacker == null ||
                context.Victim == null)
                return;

            Pawn victim = context.Victim;

            if (victim.Dead || victim.health == null)
                return;

            // Toxic only on biological thingies
            if (victim.RaceProps == null ||
                !victim.RaceProps.IsFlesh ||
                victim.RaceProps.IsMechanoid)
                return;

            float damage = context.DamageAmount;
            float effectStrength = context.EffectStrength;

            if (damage <= 0f || effectStrength <= 0f)
                return;

            // DIvive by 0 exception
            float bodySize = Mathf.Max(0.1f, victim.BodySize);

            // Toxic resistance
            float resistance = Mathf.Clamp01(
                victim.GetStatValue(StatDefOf.ToxicResistance)
            );

            // Check for Toxic before adding new one
            float rawDose =
                damage *
                ToxicCoefficient *
                (1f - resistance) /
                bodySize *
                (10f * effectStrength);

            // Max Toxic
            float capacity =
                (0.18f + 0.2f * effectStrength) /
                Mathf.Sqrt(Mathf.Max(1f, bodySize));

            if (rawDose <= 0f || capacity <= 0f)
                return;

            float toxicIncrease =
                rawDose * capacity / (rawDose + capacity);

            if (toxicIncrease <= 0f)
                return;

            HediffDef toxicDef = HediffDefOf.ToxicBuildup;

            if (toxicDef == null)
            {
                Log.Error("[UET] Missing HediffDef: ToxicBuildup");
                return;
            }

            // Toxic for whole body
            Hediff toxic = victim.health.hediffSet
                .GetFirstHediffOfDef(toxicDef);

            float previousSeverity =
                toxic != null ? toxic.Severity : 0f;

            if (toxic == null)
            {
                toxic = HediffMaker.MakeHediff(
                    toxicDef,
                    victim
                );

                // Severity before Hediff
                toxic.Severity = toxicIncrease;
                victim.health.AddHediff(toxic);
            }
            else
            {
                toxic.Severity += toxicIncrease;
            }

            float actualIncrease = Mathf.Max(
                0f,
                toxic.Severity - previousSeverity);

            context.Report(
                "UET_Message_ToxicBuildup".Translate(
                    context.Attacker.LabelShort,
                    victim.LabelShort,
                    actualIncrease.ToString("P1"),
                    previousSeverity.ToString("P1"),
                    toxic.Severity.ToString("P1")));
        }
    }
}