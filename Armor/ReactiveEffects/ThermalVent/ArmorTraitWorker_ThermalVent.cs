using RimWorld;
using UniqueEquipmentTraits.Effects;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public class ArmorTraitWorker_ThermalVent
        : ArmorTraitWorker
    {
        public static float GetActivationChance(
            QualityCategory quality)
        {
            return WeaponTraitQuality.GetEffectStrength(
                quality);
        }

        public static int GetCooldownTicks(
            QualityCategory quality)
        {
            return quality == QualityCategory.Legendary
                ? 600
                : 900;
        }

        public override bool CanActivate(
            ArmorTraitActivationContext context)
        {
            return context != null &&
                   context.Defender != null &&
                   context.Apparel != null &&
                   context.InjurySeverity > 0f &&
                   UETThermalVentUtility.HasTargets(
                       context.Defender) &&
                   !UETThermalVentGuard.IsActive;
        }

        public override float GetActivationChance(
            ArmorTraitActivationContext context)
        {
            if (context == null ||
                context.Apparel == null)
            {
                return 0f;
            }

            QualityCategory quality;

            if (!context.Apparel.TryGetQuality(out quality))
                return 0f;

            return GetActivationChance(quality);
        }

        public override int GetCooldownTicks(
            ArmorTraitActivationContext context)
        {
            if (context == null ||
                context.Apparel == null)
            {
                return 900;
            }

            QualityCategory quality;

            if (!context.Apparel.TryGetQuality(out quality))
                return 900;

            return GetCooldownTicks(quality);
        }

        public override bool TryActivate(
            ArmorTraitActivationContext context)
        {
            if (!CanActivate(context))
                return false;

            QualityCategory quality;

            if (!context.Apparel.TryGetQuality(out quality))
                return false;

            int affectedTargets =
                UETThermalVentUtility.Emit(
                    context.Defender,
                    quality);

            if (affectedTargets <= 0)
                return false;

            string messageKey =
                affectedTargets == 1
                    ? "UET_Message_ThermalVentSingle"
                    : "UET_Message_ThermalVentMultiple";

            string description =
                messageKey.Translate(
                    context.Defender.LabelShort,
                    context.Apparel.LabelShort,
                    affectedTargets);

            UETCombatLog.Record(
                context.Trait,
                context.Defender,
                description,
                context.Attacker);

            return true;
        }
    }
}