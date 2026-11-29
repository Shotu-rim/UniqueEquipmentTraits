using UniqueEquipmentTraits.Core;
using Verse;

namespace UniqueEquipmentTraits.Effects
{
    public class StormboundEffect : UETEffect
    {
        public override void Apply(UETEffectContext context)
        {
            if (context == null ||
                context.Attacker == null ||
                context.Victim == null)
                return;

            Pawn victim = context.Victim;

            if (victim.Dead || victim.Downed)
                return;

            if (victim.RaceProps == null ||
                !victim.RaceProps.IsMechanoid)
                return;

            int stunTicks =
                UETStunUtility.CalculateStormboundTicks(
                    context.Quality,
                    victim.BodySize
                );

            if (stunTicks <= 0)
                return;

            UETStunUtility.ApplyEMPStun(
                context.Attacker,
                victim,
                stunTicks
            );

            context.Report(
                "UET_Message_StormboundStun".Translate(
                    context.Attacker.LabelShort,
                    victim.LabelShort,
                    UETTimeUtility.FormatTicks(stunTicks)));
        }
    }
}