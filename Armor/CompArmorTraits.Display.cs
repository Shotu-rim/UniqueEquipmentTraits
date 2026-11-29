
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor
{
    public partial class CompArmorTraits
    {
        public override string CompTipStringExtra()
        {
            if (traits == null || traits.Count == 0)
                return null;

            return "UET_Common_TraitList".Translate(
                "UET_Common_ArmorTraits".Translate(),
                traits.Where(t => t != null)
                      .Select(t => t.label)
                      .ToCommaList()
                      .CapitalizeFirst());
        }
        public override string CompInspectStringExtra()
        {
            if (traits == null || traits.Count == 0)
                return null;

            return "UET_Common_TraitList".Translate(
                "UET_Common_ArmorTraits".Translate(),
                traits.Where(t => t != null)
                      .Select(t => t.label)
                      .ToCommaList()
                      .CapitalizeFirst());
        }
        public override IEnumerable<StatDrawEntry> SpecialDisplayStats()
        {
            if (traits == null || traits.Count == 0)
                yield break;

            List<ArmorTraitDef> validTraits =
                traits.Where(t => t != null).ToList();

            if (validTraits.Count == 0)
                yield break;

            StringBuilder description =
                new StringBuilder();

            description.AppendLine(
                "UET_Common_ArmorTraitsDesc".Translate());

            description.AppendLine();


            foreach (ArmorTraitDef trait in validTraits)
            {
                description.AppendLine(
                    trait.LabelCap.Colorize(
                        ColorLibrary.Yellow));

                description.AppendLine(
                    trait.description);

                if (trait.boostedSkill != null)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        int bonus = 0;

                        if (quality == QualityCategory.Masterwork &&
                            !trait.legendaryOnly)
                        {
                            bonus = trait.masterworkSkillBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            bonus = trait.legendarySkillBonus;
                        }

                        if (bonus > 0)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_SkillBonus".Translate(
                                    trait.boostedSkill.LabelCap,
                                    bonus)
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }


                if (trait.masterworkDodgeMultiplier > 0f ||
                    trait.legendaryDodgeMultiplier > 0f ||
                    trait.masterworkDodgeFlatBonus > 0f ||
                    trait.legendaryDodgeFlatBonus > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float multiplier = 0f;
                        float flatBonus = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            multiplier =
                                trait.masterworkDodgeMultiplier;

                            flatBonus =
                                trait.masterworkDodgeFlatBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            multiplier =
                                trait.legendaryDodgeMultiplier;

                            flatBonus =
                                trait.legendaryDodgeFlatBonus;
                        }

                        if (multiplier > 0f || flatBonus > 0f)
                        {
                            description.AppendLine();

                            if (multiplier > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_MeleeDodgeRelative".Translate(
                                        (multiplier * 100f).ToString("0.#"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }

                            if (flatBonus > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_MeleeDodgeFlat".Translate(
                                        (flatBonus * 100f).ToString("0.#"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }
                        }
                    }
                }

                if (trait.masterworkCriticalChance > 0f ||
                    trait.legendaryCriticalChance > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float criticalChance = 0f;
                        float criticalDamageBonus = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            criticalChance =
                                trait.masterworkCriticalChance;

                            criticalDamageBonus =
                                trait.masterworkCriticalDamageBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            criticalChance =
                                trait.legendaryCriticalChance;

                            criticalDamageBonus =
                                trait.legendaryCriticalDamageBonus;
                        }

                        if (criticalChance > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_CriticalChance".Translate(
                                    (criticalChance * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Stat_CriticalDamage".Translate(
                                    (criticalDamageBonus * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }

                // Neural heat recovery and meditation focus gain
                if (trait.masterworkNeuralHeatRecoveryBonus > 0f ||
                    trait.legendaryNeuralHeatRecoveryBonus > 0f ||
                    trait.masterworkMeditationFocusGainBonus > 0f ||
                    trait.legendaryMeditationFocusGainBonus > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float recoveryBonus = 0f;
                        float meditationBonus = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            recoveryBonus =
                                trait.masterworkNeuralHeatRecoveryBonus;

                            meditationBonus =
                                trait.masterworkMeditationFocusGainBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            recoveryBonus =
                                trait.legendaryNeuralHeatRecoveryBonus;

                            meditationBonus =
                                trait.legendaryMeditationFocusGainBonus;
                        }

                        if (recoveryBonus > 0f || meditationBonus > 0f)
                        {
                            description.AppendLine();

                            if (recoveryBonus > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_NeuralHeatRecovery".Translate(
                                        (recoveryBonus * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }

                            if (meditationBonus > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_MeditationFocusGain".Translate(
                                        (meditationBonus * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }
                        }
                    }
                }

                if (trait.masterworkImmunityGainBonus > 0f ||
                    trait.legendaryImmunityGainBonus > 0f ||
                    trait.masterworkDiseaseRiskReduction > 0f ||
                    trait.legendaryDiseaseRiskReduction > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float immunityBonus = 0f;
                        float diseaseReduction = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            immunityBonus =
                                trait.masterworkImmunityGainBonus;

                            diseaseReduction =
                                trait.masterworkDiseaseRiskReduction;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            immunityBonus =
                                trait.legendaryImmunityGainBonus;

                            diseaseReduction =
                                trait.legendaryDiseaseRiskReduction;
                        }

                        if (immunityBonus > 0f ||
                            diseaseReduction > 0f)
                        {
                            description.AppendLine();

                            if (immunityBonus > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_ImmunityGain".Translate(
                                        (immunityBonus * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }

                            if (diseaseReduction > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_DiseaseRisk".Translate(
                                        (diseaseReduction * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }
                        }
                    }
                }
                // Overdrive
                if (trait.defName == "UET_Overdrive")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float speedBonus =
                            ArmorTraitOverdriveUtility.GetSpeedBonus(
                                quality);

                        int durationTicks =
                            ArmorTraitOverdriveUtility.GetDurationTicks(
                                quality);

                        int exhaustedTicks =
                            ArmorTraitOverdriveUtility.GetExhaustedTicks(
                                quality);

                        float penalty =
                            ArmorTraitOverdriveUtility.GetExhaustedPenalty(
                                quality);

                        int cooldownTicks =
                            ArmorTraitOverdriveUtility.GetCooldownTicks();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Overdrive_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_MovementSpeed".Translate(
                                (speedBonus * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_AttackSpeed".Translate(
                                (speedBonus * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Duration".Translate(
                                UETTimeUtility.FormatTicks(durationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Aftereffect".Translate(
                                "UET_Armor_Overdrive_Aftereffect".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Stat_MovingPenalty".Translate(
                                (penalty * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Stat_ManipulationPenalty".Translate(
                                (penalty * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_Overdrive_ExhaustionTime".Translate(
                                UETTimeUtility.FormatTicks(exhaustedTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Armor_Overdrive_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Overdrive_Exhaustion".Translate());

                        description.AppendLine(
                            "UET_Armor_Overdrive_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Common_ConsumesCharge".Translate());
                    }
                }

                // Technomancer
                if (trait.defName == "UET_Technomancer")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float capacityBonus =
                            ArmorTraitTechnomancerUtility
                                .GetCapacityBonus(quality);

                        float radius =
                            ArmorTraitTechnomancerUtility.GetRadius(
                                quality);

                        int durationTicks =
                            ArmorTraitTechnomancerUtility
                                .GetDurationTicks(quality);

                        int cooldownTicks =
                            ArmorTraitTechnomancerUtility
                                .GetCooldownTicks();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Technomancer_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_MovingBonus".Translate(
                                (capacityBonus * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_ManipulationBonus".Translate(
                                (capacityBonus * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_EffectRadius".Translate(
                                radius.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Duration".Translate(
                                UETTimeUtility.FormatTicks(durationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Technomancer_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_Targets".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_Multiplicative".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_NoMechanitor".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_NoTargetLimit".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_NoStack".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_ChargeCost".Translate());

                        description.AppendLine(
                            "UET_Armor_Technomancer_EmptyPulse".Translate());

                        description.AppendLine(
                            "UET_Common_RequiresBiotech".Translate());
                    }
                }

                // Systemshock
                if (trait.defName == "UET_Systemshock")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float range =
                            ArmorTraitSystemshockUtility.GetRange(
                                quality);

                        float radius =
                            ArmorTraitSystemshockUtility.GetRadius(
                                quality);

                        int cooldownTicks =
                            ArmorTraitSystemshockUtility
                                .GetCooldownTicks(quality);

                        int goodwillPenalty =
                            ArmorTraitSystemshockUtility
                                .GetGoodwillPenalty(quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Systemshock_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Systemshock_Radius".Translate(
                                radius.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_GoodwillPenaltyPerFaction".Translate(
                                goodwillPenalty)
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Common_FriendlyFireYes".Translate()
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_Systemshock_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_Adaptation".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_NoFalloff".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_WallBlock".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_FriendlyFire".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_Goodwill".Translate());

                        description.AppendLine(
                            "UET_Common_GoodwillOncePerFaction".Translate());

                        description.AppendLine(
                            "UET_Armor_Systemshock_ChargeCost".Translate());
                    }
                }
                // Medic
                if (trait.defName == "UET_Medic")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float range =
                            ArmorTraitMedicUtility.GetRange(
                                quality);

                        float healingPool =
                            ArmorTraitMedicUtility.GetHealingPool(
                                quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Medic_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Medic_HealingPool".Translate(
                                healingPool.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Medic_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Medic_Distribution".Translate());

                        description.AppendLine(
                            "UET_Armor_Medic_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Armor_Medic_UnusedHealing".Translate());

                        description.AppendLine(
                            "UET_Armor_Medic_ChargeCost".Translate());
                    }
                }
                // Berserk
                if (trait.defName == "UET_Berserk")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float maxSensitivity =
                            ArmorTraitBerserkUtility
                                .GetMaxPsychicSensitivity();

                        int durationTicks =
                            ArmorTraitBerserkUtility.GetDurationTicks(
                                quality,
                                1f);

                        int maxDurationTicks =
                            ArmorTraitBerserkUtility.GetDurationTicks(
                                quality,
                                maxSensitivity);

                        float range =
                            ArmorTraitBerserkUtility.GetRange();

                        int goodwillPenalty =
                            ArmorTraitBerserkUtility.GetGoodwillPenalty(
                                quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Berserk_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Berserk_BaseTime".Translate(
                                UETTimeUtility.FormatTicks(durationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Berserk_MaxTime".Translate(
                                UETTimeUtility.FormatTicks(maxDurationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_GoodwillPenalty".Translate(
                                goodwillPenalty)
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_Berserk_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Berserk_Scaling".Translate(
                                (maxSensitivity * 100f).ToString("0.##")));

                        description.AppendLine(
                            "UET_Armor_Berserk_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Armor_Berserk_Goodwill".Translate());
                    }
                }

                // Reinforced
                if (trait.masterworkArmorRatingBonus > 0f ||
                    trait.legendaryArmorRatingBonus > 0f ||
                    trait.masterworkMassIncrease > 0f ||
                    trait.legendaryMassIncrease > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float armorBonus = 0f;
                        float massIncrease = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            armorBonus =
                                trait.masterworkArmorRatingBonus;

                            massIncrease =
                                trait.masterworkMassIncrease;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            armorBonus =
                                trait.legendaryArmorRatingBonus;

                            massIncrease =
                                trait.legendaryMassIncrease;
                        }

                        if (armorBonus > 0f || massIncrease > 0f)
                        {
                            description.AppendLine();

                            if (armorBonus > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_ArmorRatingBonus".Translate(
                                        (armorBonus * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }

                            if (massIncrease > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_MassIncrease".Translate(
                                        (massIncrease * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.RedReadable));
                            }
                        }
                    }
                }

                // Lightweight
                if (trait.masterworkLightweightMassReduction > 0f ||
                    trait.legendaryLightweightMassReduction > 0f ||
                    trait.masterworkLightweightArmorPenalty > 0f ||
                    trait.legendaryLightweightArmorPenalty > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float massReduction = 0f;
                        float armorPenalty = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            massReduction =
                                trait.masterworkLightweightMassReduction;

                            armorPenalty =
                                trait.masterworkLightweightArmorPenalty;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            massReduction =
                                trait.legendaryLightweightMassReduction;

                            armorPenalty =
                                trait.legendaryLightweightArmorPenalty;
                        }

                        if (massReduction > 0f || armorPenalty > 0f)
                        {
                            description.AppendLine();

                            if (massReduction > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_MassReduction".Translate(
                                        (massReduction * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.Green));
                            }

                            if (armorPenalty > 0f)
                            {
                                description.AppendLine(
                                    "UET_Stat_ArmorRatingPenalty".Translate(
                                        (armorPenalty * 100f).ToString("0.##"))
                                    .ToString()
                                    .Colorize(ColorLibrary.RedReadable));
                            }
                        }
                    }
                }

                // Acceleration
                if (trait.meleeCooldownReduction > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float reduction = 0f;

                        if (quality == QualityCategory.Masterwork)
                            reduction = 0.15f;
                        else if (quality == QualityCategory.Legendary)
                            reduction = 0.25f;

                        if (reduction > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_MeleeCooldown".Translate(
                                    (reduction * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }


                // Regeneration
                if (trait.masterworkRegenerationInterval > 0f ||
                    trait.legendaryRegenerationInterval > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float interval = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            interval =
                                trait.masterworkRegenerationInterval;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            interval =
                                trait.legendaryRegenerationInterval;
                        }

                        if (interval > 0f)
                        {
                            float intervalTicks = interval * 60f;

                            float healingPerDay =
                                UETTimeUtility.TicksPerDay /
                                intervalTicks;

                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_RegenerationPerDay".Translate(
                                    healingPerDay.ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Stat_HealingIntervalTime".Translate(
                                    UETTimeUtility.FormatTicks(
                                        Mathf.RoundToInt(intervalTicks)))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }
                // Craftsmanship
                if (trait.masterworkCraftsmanshipChance > 0f ||
                    trait.legendaryCraftsmanshipChance > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float chance = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            chance =
                                trait.masterworkCraftsmanshipChance;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            chance =
                                trait.legendaryCraftsmanshipChance;
                        }

                        if (chance > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_CraftingQuality".Translate(
                                    (chance * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }

                // Empowered
                if (trait.masterworkCapacityBonus > 0f ||
                    trait.legendaryCapacityBonus > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float bonus = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            bonus = trait.masterworkCapacityBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            bonus = trait.legendaryCapacityBonus;
                        }

                        if (bonus > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_CapacityBonus".Translate(
                                    (bonus * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }

                // Thorns
                if (trait.defName == "UET_Thorns")
                {
                    QualityCategory quality;
                    Apparel apparel = parent as Apparel;

                    if (apparel != null &&
                        parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float baseReflection =
                            UETThornsUtility.GetBaseReflection(
                                quality);

                        float reflectionFactor =
                            UETThornsUtility.GetReflectionFactor(
                                apparel);

                        float maxMassBonus =
                            UETThornsUtility.GetMaxMassBonus(
                                quality);

                        float currentMassBonus =
                            reflectionFactor - baseReflection;

                        float maxReflection =
                            baseReflection + maxMassBonus;

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Armor_Thorns_BaseReflection".Translate(
                                (baseReflection * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Thorns_MassBonus".Translate(
                                (currentMassBonus * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Thorns_TotalReflection".Translate(
                                (reflectionFactor * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Thorns_MaxReflection".Translate(
                                (maxReflection * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Thorns_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Thorns_MassScaling".Translate());

                        description.AppendLine(
                            "UET_Common_RequiresInjury".Translate());

                        description.AppendLine(
                            "UET_Armor_Thorns_NoChain".Translate());
                    }
                }
                // Thermal Vent
                if (trait.defName == "UET_ThermalVent")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float activationChance =
                            ArmorTraitWorker_ThermalVent
                                .GetActivationChance(quality);

                        int cooldownTicks =
                            ArmorTraitWorker_ThermalVent
                                .GetCooldownTicks(quality);

                        int damage =
                            UETThermalVentUtility.GetDamagePool(
                                quality);

                        float radius =
                            UETThermalVentUtility.GetRadius();

                        int maxHitParts =
                            UETThermalVentUtility.GetMaxHitParts();

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_ActivationChance".Translate(
                                (activationChance * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_ThermalVent_Damage".Translate(damage)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_EffectRadius".Translate(
                                radius.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_ThermalVent_MaxHitParts".Translate(
                                maxHitParts)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_RequiresInjury".Translate());

                        description.AppendLine(
                            "UET_Armor_ThermalVent_Distribution".Translate());

                        description.AppendLine(
                            "UET_Armor_ThermalVent_FriendlyFire".Translate());
                    }
                }
                // Shock
                if (trait.defName == "UET_Shock")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float shockChance =
                            ArmorTraitWorker_Shock
                                .GetShockChance(quality);

                        int stunTicks =
                            ArmorTraitWorker_Shock
                                .GetStunTicks(quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Stat_StunChance".Translate(
                                (shockChance * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_StunTime".Translate(
                                UETTimeUtility.FormatTicks(stunTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Shock_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Shock_Restrictions".Translate());
                    }
                }
                // Riposte
                if (trait.defName == "UET_Riposte")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float disarmChance =
                            ArmorTraitWorker_Riposte
                                .GetDisarmChance(quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Stat_DisarmChance".Translate(
                                (disarmChance * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Riposte_Effect".Translate());
                    }
                }
                // Hemostasis
                if (trait.defName == "UET_Hemostasis")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float threshold =
                            HemostasisUtility.GetThresholdInterval();

                        float baseChance =
                            HemostasisUtility.GetBaseActivationChance(
                                quality);

                        float chancePerThreshold =
                            HemostasisUtility.GetChancePerThreshold(
                                quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Armor_Hemostasis_Threshold".Translate(
                                (threshold * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Hemostasis_BaseChance".Translate(
                                (baseChance * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Hemostasis_AdditionalChance".Translate(
                                (chancePerThreshold * 100f).ToString("0.##"),
                                (threshold * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Hemostasis_Trigger".Translate());

                        description.AppendLine(
                            "UET_Armor_Hemostasis_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Hemostasis_Reopening".Translate());

                        description.AppendLine(
                            "UET_Common_ConsumesChargeOnAttempt".Translate());
                    }
                }
                // Hemocatalyst
                if (trait.defName == "UET_Hemocatalyst")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float activationChance =
                            ArmorTraitWorker_Hemocatalyst
                                .GetActivationChance(quality);

                        float focusPerDamage =
                            UETHemocatalystUtility.CalculateFocusGain(
                                quality,
                                1f);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_ActivationChance".Translate(
                                (activationChance * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Hemocatalyst_FocusGain".Translate(
                                (focusPerDamage * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Hemocatalyst_Requirements".Translate());
                    }
                }
                // Aegis
                if (trait.defName == "UET_Aegis")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float reduction =
                            ArmorTraitWorker_Aegis
                                .GetDurabilityCostReduction(quality);

                        float durabilityCost = 1f - reduction;

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Armor_Aegis_Absorption".Translate()
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Aegis_DurabilityCost".Translate(
                                (durabilityCost * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Aegis_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Aegis_Rounding".Translate());
                    }
                }
                // Productivity
                if (trait.masterworkWorkSpeedBonus > 0f ||
                    trait.legendaryWorkSpeedBonus > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float workSpeedBonus = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            workSpeedBonus =
                                trait.masterworkWorkSpeedBonus;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            workSpeedBonus =
                                trait.legendaryWorkSpeedBonus;
                        }

                        if (workSpeedBonus > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_WorkSpeed".Translate(
                                    (workSpeedBonus * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }
                // Neutrality
                if (trait.masterworkMentalBreakBlockChance > 0f ||
                    trait.legendaryMentalBreakBlockChance > 0f)
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality))
                    {
                        float chance = 0f;

                        if (quality == QualityCategory.Masterwork)
                        {
                            chance =
                                trait.masterworkMentalBreakBlockChance;
                        }
                        else if (quality == QualityCategory.Legendary)
                        {
                            chance =
                                trait.legendaryMentalBreakBlockChance;
                        }

                        if (chance > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_MentalBreakPrevention".Translate(
                                    (chance * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }
                // Mind Cleansing
                if (trait.defName == "UET_MindCleansing")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        int paralysisTicks =
                            ArmorTraitMindCleansingUtility
                                .GetParalysisTicks(quality);

                        int cooldownTicks =
                            ArmorTraitMindCleansingUtility
                                .GetCooldownTicks(quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_MindCleansing_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_MindCleansing_HeatRemoval".Translate()
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_MindCleansing_ParalysisTime".Translate(
                                UETTimeUtility.FormatTicks(paralysisTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_MindCleansing_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_MindCleansing_Paralysis".Translate());

                        description.AppendLine(
                            "UET_Armor_MindCleansing_Requirements".Translate());

                        description.AppendLine(
                            "UET_Armor_MindCleansing_Restrictions".Translate());
                    }
                }

                // Kindle
                if (trait.defName == "UET_Kindle")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float range =
                            ArmorTraitKindleUtility.GetRange(
                                quality);

                        float fireSize =
                            ArmorTraitKindleUtility.GetFireSize();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        int cooldownTicks =
                            ArmorTraitKindleUtility.GetCooldownTicks();

                        int goodwillPenalty =
                            ArmorTraitKindleUtility.GetGoodwillPenalty(
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Kindle_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Kindle_FireSize".Translate(
                                fireSize.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_GoodwillPenalty".Translate(
                                goodwillPenalty)
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_Kindle_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Kindle_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Armor_Kindle_ChargeCost".Translate());

                        description.AppendLine(
                            "UET_Armor_Kindle_Goodwill".Translate());
                    }
                }
                // Toxic Cloud
                if (trait.defName == "UET_ToxicCloud")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float range =
                            ArmorTraitToxicCloudUtility.GetRange(
                                quality);

                        int gasAmount =
                            ArmorTraitToxicCloudUtility.GetGasAmount();

                        int cooldownTicks =
                            ArmorTraitToxicCloudUtility
                                .GetCooldownTicks();

                        int goodwillPenalty =
                            ArmorTraitToxicCloudUtility
                                .GetGoodwillPenalty(quality);

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_ToxicCloud_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_GasAmount".Translate(
                                gasAmount)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_GoodwillPenaltyPerFaction".Translate(
                                goodwillPenalty)
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Common_FriendlyFireYes".Translate()
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_GasMechanics".Translate());

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_NoDirectDamage".Translate());

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_FriendlyFire".Translate());

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_Requirements".Translate());

                        description.AppendLine(
                            "UET_Armor_ToxicCloud_Goodwill".Translate());

                        description.AppendLine(
                            "UET_Common_GoodwillOncePerFaction".Translate());

                        description.AppendLine(
                            "UET_Common_ConsumesCharge".Translate());

                        description.AppendLine(
                            "UET_Common_RequiresBiotech".Translate());
                    }
                }
                // Stunning Pulse
                if (trait.defName == "UET_StunningPulse")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        int stunTicks =
                            ArmorTraitStunningPulseUtility.GetStunTicks(
                                quality);

                        float range =
                            ArmorTraitStunningPulseUtility.GetRange();

                        int cooldownTicks =
                            ArmorTraitStunningPulseUtility
                                .GetCooldownTicks();

                        int adaptationTicks =
                            ArmorTraitStunningPulseUtility
                                .GetAdaptationTicks();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_StunningPulse_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_StunTime".Translate(
                                UETTimeUtility.FormatTicks(stunTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_StunningPulse_AdaptationTime".Translate(
                                UETTimeUtility.FormatTicks(adaptationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Red));

                        description.AppendLine(
                            "UET_Armor_StunningPulse_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_StunningPulse_NoDamage".Translate());

                        description.AppendLine(
                            "UET_Armor_StunningPulse_Adaptation".Translate());

                        description.AppendLine(
                            "UET_Armor_StunningPulse_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Armor_StunningPulse_ChargeCost".Translate());
                    }
                }

                // Shredding
                if (trait.defName == "UET_Shredding")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float bleedingMultiplier =
                            ArmorTraitShreddingUtility
                                .GetBleedingMultiplier(quality);

                        float range =
                            ArmorTraitShreddingUtility.GetRange(
                                quality);

                        int cooldownTicks =
                            ArmorTraitShreddingUtility.GetCooldownTicks();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Shredding_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_BleedingMultiplier".Translate(
                                bleedingMultiplier.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Stat_BleedingIncrease".Translate(
                                ((bleedingMultiplier - 1f) * 100f)
                                    .ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Shredding_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Shredding_NoDamage".Translate());

                        description.AppendLine(
                            "UET_Armor_Shredding_Duration".Translate());

                        description.AppendLine(
                            "UET_Armor_Shredding_Stacking".Translate());

                        description.AppendLine(
                            "UET_Armor_Shredding_NewInjuries".Translate());

                        description.AppendLine(
                            "UET_Armor_Shredding_Requirements".Translate());

                        description.AppendLine(
                            "UET_Common_ConsumesCharge".Translate());
                    }
                }

                // Oppression
                if (trait.defName == "UET_Oppression")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float baseSlowdown =
                            ArmorTraitOppressionUtility.GetBaseSlowdown(
                                quality);

                        float maxSlowdown =
                            ArmorTraitOppressionUtility.GetMaxSlowdown(
                                quality);

                        float maxEquipmentResistance =
                            ArmorTraitOppressionUtility
                                .GetMaxEquipmentResistance();

                        float range =
                            ArmorTraitOppressionUtility.GetRange(
                                quality);

                        int durationTicks =
                            ArmorTraitOppressionUtility.GetDurationTicks(
                                quality);

                        int cooldownTicks =
                            ArmorTraitOppressionUtility.GetCooldownTicks();

                        int maxCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Oppression_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Oppression_BaseSlowdown".Translate(
                                (baseSlowdown * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Oppression_MaxSlowdown".Translate(
                                (maxSlowdown * 100f).ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Duration".Translate(
                                UETTimeUtility.FormatTicks(durationTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Range".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_MaxCharges".Translate(maxCharges)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Oppression_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Oppression_Susceptibility".Translate());

                        description.AppendLine(
                            "UET_Armor_Oppression_Resistance".Translate());

                        description.AppendLine(
                            "UET_Armor_Oppression_EquipmentResistance".Translate(
                                (maxEquipmentResistance * 100f)
                                    .ToString("0.##")));

                        description.AppendLine(
                            "UET_Armor_Oppression_NoStack".Translate());

                        description.AppendLine(
                            "UET_Common_ConsumesCharge".Translate());
                    }
                }
                // Skybound
                if (trait.defName == "UET_Skybound")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        float range =
                            ArmorTraitSkyboundUtility.GetJumpRange(
                                quality);

                        int cooldownTicks =
                            ArmorTraitSkyboundUtility.GetCooldownTicks(
                                quality);

                        description.AppendLine();

                        description.AppendLine(
                            "UET_Common_Ability".Translate(
                                "UET_Armor_Skybound_Ability".Translate())
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Skybound_JumpRange".Translate(
                                range.ToString("0.##"))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Common_Cooldown".Translate(
                                UETTimeUtility.FormatTicks(cooldownTicks))
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_Skybound_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_Skybound_Requirements".Translate());

                        description.AppendLine(
                            "UET_Armor_Skybound_Restrictions".Translate());

                        description.AppendLine(
                            "UET_Common_NoChargeCost".Translate());

                        description.AppendLine(
                            "UET_Armor_Skybound_Cooldown".Translate());
                    }
                }

                // Neural Deafness
                if (trait.defName == "UET_NeuralDeafness")
                {
                    QualityCategory quality;

                    if (parent.TryGetQuality(out quality) &&
                        (quality == QualityCategory.Masterwork ||
                         quality == QualityCategory.Legendary))
                    {
                        description.AppendLine();

                        description.AppendLine(
                            "UET_Stat_PsychicSensitivity".Translate(0)
                            .ToString()
                            .Colorize(ColorLibrary.Green));

                        description.AppendLine(
                            "UET_Armor_NeuralDeafness_Effect".Translate());

                        description.AppendLine(
                            "UET_Armor_NeuralDeafness_Restrictions".Translate());

                        if (quality == QualityCategory.Legendary)
                        {
                            float range =
                                ArmorTraitSilenceUtility.GetRange();

                            int durationTicks =
                                ArmorTraitSilenceUtility.GetDurationTicks();

                            int maxCharges =
                                ArmorTraitChargeUtility.GetMaxCharges(
                                    trait,
                                    quality);

                            description.AppendLine();

                            description.AppendLine(
                                "UET_Common_Ability".Translate(
                                    "UET_Armor_Silence_Ability".Translate())
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Stat_TargetPsychicSensitivity".Translate(0)
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Common_Range".Translate(
                                    range.ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Common_Duration".Translate(
                                    UETTimeUtility.FormatTicks(durationTicks))
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Common_MaxCharges".Translate(maxCharges)
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Armor_Silence_Effect".Translate());

                            description.AppendLine(
                                "UET_Armor_Silence_NoStack".Translate());

                            description.AppendLine(
                                "UET_Common_ConsumesCharge".Translate());
                        }
                        else
                        {
                            description.AppendLine(
                                "UET_Armor_Silence_LegendaryOnly".Translate());
                        }
                    }
                }

                // Elemental and environmental immunities
                string immunityName = null;

                switch (trait.defName)
                {
                    case "UET_HeatImmunity":
                        immunityName = "UET_Stat_HeatImmunity".Translate();
                        break;

                    case "UET_ColdImmunity":
                        immunityName = "UET_Stat_ColdImmunity".Translate();
                        break;

                    case "UET_AcidImmunity":
                        immunityName = "UET_Stat_AcidImmunity".Translate();
                        break;

                    case "UET_ElectricityImmunity":
                        immunityName = "UET_Stat_ElectricityImmunity".Translate();
                        break;

                    case "UET_ToxicImmunity":
                        immunityName = "UET_Stat_ToxicImmunity".Translate();
                        break;

                    case "UET_VacuumImmunity":
                        immunityName = "UET_Stat_VacuumImmunity".Translate();
                        break;
                }
                // Resistances
                if (immunityName != null)
                {
                    QualityCategory immunityQuality;

                    if (parent != null &&
                        parent.TryGetQuality(out immunityQuality))
                    {
                        float reduction = 0f;

                        if (immunityQuality ==
                            QualityCategory.Masterwork)
                        {
                            reduction =
                                trait.masterworkImmunityReduction;
                        }
                        else if (immunityQuality ==
                                 QualityCategory.Legendary)
                        {
                            reduction =
                                trait.legendaryImmunityReduction;
                        }

                        reduction = Mathf.Clamp01(reduction);

                        if (reduction > 0f)
                        {
                            description.AppendLine();

                            description.AppendLine(
                                "UET_Stat_ImmunityReduction".Translate(
                                    immunityName,
                                    (reduction * 100f).ToString("0.##"))
                                .ToString()
                                .Colorize(ColorLibrary.Green));

                            description.AppendLine(
                                "UET_Stat_ImmunityProtection".Translate());

                            description.AppendLine(
                                "UET_Stat_ImmunityNoStack".Translate());
                        }
                    }
                }

                float moveSpeedBonus =
                    ArmorTraitMoveSpeedUtility.GetItemBonus(
                        parent as Apparel,
                        trait);

                if (moveSpeedBonus > 0f)
                {
                    description.AppendLine();

                    description.AppendLine(
                        "UET_Stat_MovementSpeed".Translate(
                            (moveSpeedBonus * 100f).ToString("0.##"))
                        .ToString()
                        .Colorize(ColorLibrary.Green));
                }
                // Global charge regeneration
                if (trait.usesCharges)
                {
                    QualityCategory chargeQuality;

                    if (parent.TryGetQuality(out chargeQuality))
                    {
                        int maximumCharges =
                            ArmorTraitChargeUtility.GetMaxCharges(
                                trait,
                                chargeQuality);

                        if (maximumCharges > 0)
                        {
                            int regenerationTicks =
                                ArmorTraitState.GetChargeRegenTicks(
                                    chargeQuality);

                            description.AppendLine();

                            description.AppendLine(
                                "UET_Common_ChargeRegenTime".Translate(
                                    UETTimeUtility.FormatTicks(
                                        regenerationTicks))
                                .ToString()
                                .Colorize(ColorLibrary.Green));
                        }
                    }
                }

                description.AppendLine();
            }


            yield return new StatDrawEntry(
                StatCategoryDefOf.BasicsImportant,
                "UET_Common_ArmorTraits".Translate(),
                validTraits.Select(t => t.label)
                           .ToCommaList()
                           .CapitalizeFirst(),
                description.ToString(),
                1104);
        }

    }
}
