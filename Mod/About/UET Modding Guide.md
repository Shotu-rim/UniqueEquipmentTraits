# UET — Mod Integration Quick Reference

A short technical reference for mod authors integrating with Unique Equipment Traits (UET). Standard equipment generally requires no dedicated compatibility patch. The classes listed below are implementation reference points, not a guaranteed stable public API.

## 1. Equipment & Crafting

- UET automatically generates unique variants for eligible melee weapons and apparel, including equipment from other mods.
- Equipment must support `CompQuality`. Do not manually create duplicate `UET_Unique_*` variants or bypass UET's variant registries.
- Crafting integration uses `GenRecipe.PostProcessProduct`. Standard crafting recipes are processed automatically when an eligible variant exists.
- Crafting and world conversion require Masterwork or Legendary source equipment. Raid conversion is a separate pipeline and accepts eligible equipment of any source quality.
- `UniqueCraftingChance.Calculate(skillLevel, quality, inspired)` exposes the crafting probability.
- Preserve quality, material, ingredients and style when implementing custom crafting pipelines.

## 2. Custom Weapon Traits

- Define a `RimWorld.WeaponTraitDef` and add `UniqueEquipmentTraits.Traits.UETTraitExtension` in `modExtensions`.
- Specify `effectClass` for custom effects. Configure `weaponCategory`, `canGenerateAlone` and other Odyssey trait properties.
- UET uses Odyssey's `CompUniqueWeapon` pipeline for trait assignment. Respect the limit of one UET weapon trait per unique weapon.
- Reuse shared effect utilities where appropriate, such as `UETDisarmUtility` for disarming effects.

## 3. Custom Armor Traits

- Define `UniqueEquipmentTraits.Core.Armor.ArmorTraitDef` with `activationType` set to Passive, Reactive or Activated.
- Configure `allowedCategories`, `allowedStuffCategories`, `commonality`, `canGenerateAlone`, `legendaryOnly` and `exclusionTags` as needed.
- Set `workerClass` to a custom `ArmorTraitWorker` implementation when custom behavior is required.
- Use `ArmorTraitCompatibility.CanApply()` before assigning traits and `CompArmorTraits.AddTrait()` instead of modifying the trait list directly.
- Each unique armor item supports one armor trait. A registered variant does not guarantee that a compatible trait exists.

## 4. Charges, Cooldowns & Activation

- Set `<usesCharges>true</usesCharges>` for charge-based armor traits.
- Charge limits are determined by `ArmorTraitChargeUtility.GetMaxCharges()`. Custom per-trait capacities currently require C# integration.
- Use `ArmorTraitState.TryConsumeCharge()` exactly once per charge-consuming activation, according to the trait's rules. Some traits consume a charge even if their secondary effect fails.
- Check `HasAvailableCharge`, `IsOnCooldown` and `IsEffectActive` where applicable.
- Cooldowns and active durations are measured in game ticks (60 ticks = 1 second).
- `ArmorTraitState` stores charge regeneration, cooldowns and active-effect timing per equipment instance.
- Use the shared activation pipeline rather than independent cooldown or charge persistence. For reactive traits, respect `blocksReactivationWhileActive`.

## 5. Combat & Combat Extended (CE)

- Custom combat systems should preserve UET's passive interception and reactive armor activation semantics.
- Reactive melee armor effects may trigger on valid hits that are fully absorbed. Do not rely exclusively on injury creation or positive damage dealt to detect hits.
- Preserve attacker, defender and hit-part information. Avoid duplicate notifications when a damage pipeline processes multiple parts or stages.
- Reference the existing `ArmorReactionAttackObserver`, `ArmorReactionInjuryObserver`, `ArmorReactionContext` and `ArmorPassiveDamageUtility` implementations when adapting custom damage pipelines.
- CE compatibility is maintained in a separate optional assembly (`UET.Compatibility.CE`). Use the corresponding compatibility implementation as a reference for CE-specific integration rather than adding CE dependencies to UET's core.

## 6. Unique Variants, World Conversion & Rewards

- Resolve existing variants through `UniqueWeaponVariantRegistry` and `UniqueArmorVariantRegistry`. Variant names are deterministic; do not construct them manually.
- `UETWorldConversionDefResolver.Resolve()` resolves registered variants. `UETWorldConversionThingFactory` demonstrates validated creation while preserving source quality, material and proportional hit points.
- World conversion is separate from crafting and raid generation. Do not apply its source-quality restrictions to unrelated generation pipelines.
- UET armor also uses `CompUniqueWeapon` for integration with Odyssey's unique reward infrastructure. **The presence of `CompUniqueWeapon` alone does not identify a weapon.**
- Weapon-only generators must check `ThingDef.IsWeapon`; equipment-tracker insertion additionally requires a valid equippable item. Use explicit apparel checks for armor-only pools.
- Preserve vanilla unique reward behavior when extending shared reward pools. Do not globally remove UET armor from Odyssey's unique generation infrastructure.
- `UniqueArmorInitializer` provides a reference for compatible armor trait assignment. Reject generated items without valid traits rather than inserting incomplete uniques.

## 7. Enemy Raid Equipment

- UET integrates through a postfix on `IncidentWorker_Raid.TryGenerateRaidInfo`, after the standard raid generation and loot pipeline has completed. It does not globally patch `PawnWeaponGenerator.TryGenerateWeaponFor()`.
- The intended production chance is 0.5% per eligible hostile humanlike pawn, not per equipment slot. A successful roll permits at most one conversion attempt.
- Candidates are worn apparel and the primary melee weapon. Ranged weapons, inventory items, existing uniques, biocoded equipment and persona weapons are excluded from conversion.
- Pawns already carrying UET unique equipment in their equipment or apparel trackers are skipped. A unique weapon from another mod does not by itself prevent eligible apparel conversion.
- Target quality is rolled independently: 95% Masterwork and 5% Legendary. Actual conversion rates may be lower when no eligible item or compatible trait exists.
- `UETRaidEquipmentEligibility`, `UETRaidEquipmentSelector`, `UETRaidEquipmentFactory` and `UETRaidEquipmentReplacer` are reference implementations for custom raid integration.
- Custom raid systems bypassing the standard hook may require their own integration. Do not run the conversion pipeline twice for the same raid.
- Do not require `Pawn.Spawned`: valid raiders may still be inside transport pods or other containers.

## 8. Alpha Armoury (AA)

- UET provides a separate optional assembly, `UET.Compatibility.AlphaArmoury`, enabled only when `sarg.alphaarmoury` is active.
- The patch filters both the generation and debug-enumeration predicates of `AlphaArmoury.ThingSetMaker_UniqueWeaponExpanded`.
- Non-weapons and all `UET_Unique_*` variants are excluded from AA's weapon pool. Other eligible unique weapons remain available under AA's original rules.
- This prevents UET armor from being inserted into `Pawn_EquipmentTracker` as a weapon and keeps UET generation independent of AA's generator.
- UET's raid postfix runs after AA's nested `GenerateRaidLoot` postfix in the standard raid pipeline. No separate AA-specific raid conversion is needed.
- Reference: `AlphaArmouryEquipmentFilter` and `Patch_UniqueWeaponExpanded_Predicates`. The latter targets compiler-generated predicates; updates to AA may require revisiting those targets.
- Other mods implementing similar unique weapon generators can reuse the filtering approach. This patch does not fix unrelated AA material-generation issues or guarantee a nonempty pool under every mod configuration.

## 9. Safe Equipment Replacement & External Compatibility

- Never change an existing item's `Thing.def` to convert it into a unique variant. Create and validate a replacement before modifying the original.
- Preserve material and proportional hit points. Respect biocoding, persona bonds, apparel coverage and equipment restrictions.
- Use the appropriate apparel or equipment tracker APIs. Do not insert apparel into a weapon tracker or manually duplicate equip/unequip notifications.
- Verify successful attachment before destroying the original. Attempt rollback on failure and destroy only unused, detached replacements.
- Isolate failures per pawn or item. Do not let optional conversion errors interrupt raid generation.
- Keep third-party compatibility patches in separate optional assemblies, conditionally loaded through `LoadFolders.xml` and guarded by target-mod activation checks.
- For Persona Weapons Unbound (PWU) and Unique Weapons Unbound (UWU), avoid duplicate variant generation and overlapping ownership of unique equipment. Respect UET's deterministic variant registry and keep any dedicated compatibility fixes external to the core assembly.
- Do not assume internal helpers are public extension points; check visibility and signatures in the current source before referencing them from another assembly.

## 10. Optional DLC Compatibility

- Odyssey is mandatory; Royalty, Biotech, Ideology and Anomaly are optional.
- Guard DLC-specific code using `ModsConfig.RoyaltyActive`, `BiotechActive`, `IdeologyActive` or `AnomalyActive`.
- Exclude unavailable DLC-dependent traits before generation or assignment.
- Do not assume a DLC-specific Def, icon, stat or ability exists. Use `GetNamedSilentFail()` and null checks for optional definitions.
- Prefer checks during initialization, generation and activation rather than every tick.
- UET's built-in DLC filtering is based on known trait `defName` values. Third-party traits need their own availability handling or explicit integration.

## 11. Compatibility Checklist

- Odyssey dependency declared in `About.xml`.
- Correct source and target quality rules for each generation pipeline.
- Correct trait categories, equipment coverage and charge consumption.
- No duplicate unique variants or conflicting components.
- Weapon-only pools explicitly exclude apparel; material-dependent items receive valid stuff.
- Equipment replacement validates tracker ownership and supports rollback.
- Optional compatibility assemblies and DLC-specific effects are safely guarded.
- Test with target mods enabled and disabled, including large raids, transport-pod arrivals, combat, death, loot and save/load where relevant.
- Verify compatibility separately on each supported RimWorld version.

Core reference implementations: `UniqueCraftingChance`, `ArmorTraitDef`, `ArmorTraitWorker`, `ArmorTraitCompatibility`, `ArmorTraitState`, `CompArmorTraits`, `UETTraitExtension`, the variant registries and the world/raid generation utilities.
