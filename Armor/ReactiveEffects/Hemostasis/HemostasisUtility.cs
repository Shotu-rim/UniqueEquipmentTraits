
using RimWorld;
using UnityEngine;

namespace UniqueEquipmentTraits.Core.Armor
{
    /// <summary>
    /// Calculates Hemostasis activation thresholds and chances.
    /// Bleed rates use RimWorld's fractional representation:
    /// 1.0 = 100%.
    /// </summary>
    internal static class HemostasisUtility
    {
        private const float ThresholdInterval = 0.5f;
        public static float GetThresholdInterval()
        {
            return ThresholdInterval;
        }

        public static float GetBaseActivationChance(
            QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Masterwork:
                    return 0.15f;

                case QualityCategory.Legendary:
                    return 0.20f;

                default:
                    return 0f;
            }
        }

        public static float GetChancePerThreshold(
            QualityCategory quality)
        {
            switch (quality)
            {
                case QualityCategory.Masterwork:
                    return 0.03f;

                case QualityCategory.Legendary:
                    return 0.05f;

                default:
                    return 0f;
            }
        }

        public static int GetThreshold(float bleedRate)
        {
            if (bleedRate <= 0f)
                return 0;

            return Mathf.FloorToInt(
                bleedRate / ThresholdInterval + 0.00001f);
        }

        public static bool CrossedThreshold(
            float previousBleedRate,
            float currentBleedRate)
        {
            return GetThreshold(currentBleedRate) >
                   GetThreshold(previousBleedRate);
        }

        public static float GetActivationChance(
            QualityCategory quality,
            float bleedRate)
        {
            int multiplier = GetThreshold(bleedRate);

            float chance =
                GetBaseActivationChance(quality) +
                GetChancePerThreshold(quality) * multiplier;

            return Mathf.Clamp01(chance);
        }

    }
}
