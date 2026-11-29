using RimWorld;
using UnityEngine;

public static class UETThornsUtility
{
    public static float GetBaseReflection(
        QualityCategory quality)
    {
        switch (quality)
        {
            case QualityCategory.Masterwork:
                return 0.25f;

            case QualityCategory.Legendary:
                return 0.35f;

            default:
                return 0f;
        }
    }

    public static float GetMassMultiplier(
        QualityCategory quality)
    {
        switch (quality)
        {
            case QualityCategory.Masterwork:
                return 0.03f;

            case QualityCategory.Legendary:
                return 0.04f;

            default:
                return 0f;
        }
    }

    public static float GetMaxMassBonus(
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

    public static float GetReflectionFactor(
        Apparel apparel)
    {
        if (apparel == null)
            return 0f;

        QualityCategory quality;

        if (!apparel.TryGetQuality(out quality))
            return 0f;

        float baseReflection =
            GetBaseReflection(quality);

        float massMultiplier =
            GetMassMultiplier(quality);

        float maxMassBonus =
            GetMaxMassBonus(quality);

        float mass = Mathf.Max(
            0f,
            apparel.GetStatValue(StatDefOf.Mass));

        float massBonus = Mathf.Min(
            maxMassBonus,
            massMultiplier * Mathf.Sqrt(mass));

        return baseReflection + massBonus;
    }

    public static float CalculateReflection(
        Apparel apparel,
        float actualDamage)
    {
        if (apparel == null || actualDamage <= 0f)
            return 0f;

        return actualDamage *
            GetReflectionFactor(apparel);
    }
}