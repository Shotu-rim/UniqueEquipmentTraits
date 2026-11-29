using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace UniqueEquipmentTraits.Core.Armor.Naming
{
    /// <summary>
    /// Provides vocabulary used to generate names for unique armor.
    /// Shared neutral nouns are loaded from localized XML.
    /// Other mods can supply custom naming vocabulary through ArmorTraitDef.
    /// </summary>
    public static class ArmorNameVocabulary
    {
        private const string NeutralNounsKey =
            "UET_Naming_ArmorNeutralNouns";

        public static IReadOnlyList<string> GetNeutralNouns()
        {
            string vocabulary =
                NeutralNounsKey.Translate().ToString();

            // Ignore missing or empty translations
            if (string.IsNullOrWhiteSpace(vocabulary) ||
                string.Equals(
                    vocabulary.Trim(),
                    NeutralNounsKey,
                    StringComparison.Ordinal))
            {
                return Array.Empty<string>();
            }

            return vocabulary
                .Split(
                    new[] { ';' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(noun => noun.Trim())
                .Where(noun => !string.IsNullOrEmpty(noun))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static IReadOnlyList<string> GetAdjectives(
            ArmorTraitDef trait)
        {
            if (trait == null || trait.nameAdjectives == null)
                return Array.Empty<string>();

            return trait.nameAdjectives;
        }

        public static IReadOnlyList<string> GetConcepts(
            ArmorTraitDef trait)
        {
            if (trait == null || trait.nameConcepts == null)
                return Array.Empty<string>();

            return trait.nameConcepts;
        }
    }
}