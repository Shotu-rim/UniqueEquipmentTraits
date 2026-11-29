using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public class Hediff_Silence : HediffWithComps
    {
        public override string LabelInBrackets
        {
            get
            {
                HediffComp_Disappears disappears =
                    this.TryGetComp<HediffComp_Disappears>();

                if (disappears == null)
                    return base.LabelInBrackets;

                return UETTimeUtility.FormatTicks(
                    disappears.ticksToDisappear);
            }
        }
    }
}