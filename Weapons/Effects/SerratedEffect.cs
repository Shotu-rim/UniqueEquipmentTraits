using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public sealed class SerratedEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            if (context == null ||
                context.Victim == null ||
                context.Victim.health == null ||
                context.Victim.Dead)
                return;

            Pawn victim = context.Victim;

            if (!victim.health.CanBleed)
                return;

            float bleedingAfterAttack =
                victim.health.hediffSet.BleedRateTotal;

            float newBleeding = Mathf.Max(
                0f,
                bleedingAfterAttack - context.BleedingBeforeAttack);

            if (newBleeding <= 0f)
                return;

            float bonus = newBleeding * context.EffectStrength;

            if (bonus <= 0f)
                return;

            HediffDef serratedDef =
                DefDatabase<HediffDef>.GetNamedSilentFail(
                    "UET_SerratedBleeding");

            if (serratedDef == null)
            {
                Log.Error(
                    "[UET] Missing HediffDef: UET_SerratedBleeding");
                return;
            }

            Hediff existing =
                victim.health.hediffSet.GetFirstHediffOfDef(
                    serratedDef);

            if (existing != null)
            {
                existing.Severity += bonus;
            }
            else
            {
                Hediff hediff = HediffMaker.MakeHediff(
                    serratedDef, victim);

                hediff.Severity = bonus;
                victim.health.AddHediff(hediff);
            }

            context.Report(
                "UET_Message_SerratedBleeding".Translate(
                    context.Attacker.LabelShort,
                    context.Victim.LabelShort,
                    bonus.ToString("P1"),
                    context.BleedingBeforeAttack.ToString("P1"),
                    newBleeding.ToString("P1"),
                    victim.health.hediffSet.BleedRateTotal.ToString("P1")));
        }
    }
}