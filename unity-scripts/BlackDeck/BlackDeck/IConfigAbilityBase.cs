using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface IConfigAbilityBase
{
	IReadOnlyList<string> Tags { get; }

	string SelfIcon { get; }

	string AfflictedIcon { get; }

	string StatusIcon { get; }

	ConfigEnums.AbilityRarityType AbilityRarityType { get; }

	string LocalizationKey { get; }

	IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys { get; }

	string ShortLocalizationKey { get; }

	string EffectLocalizationKey { get; }

	float CustomValue { get; }

	float PowerPoints { get; }

	float Balance { get; }

	bool UseStrength { get; }

	IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType { get; }

	int TargetCount { get; }

	ConfigEnums.AbilityTargetType TargetType { get; }

	ConfigEnums.AbilityTargetFilterType TargetFilterType { get; }

	ConfigEnums.AbilityTargetPriorityMode TargetPriorityMode { get; }

	IReadOnlyList<IAbilitiesTargetTags> TargetTags { get; }

	bool CalculateTurnsBeforeGiftCards { get; }

	int Turns { get; }

	int Limit { get; }

	int LimitTriggersPerTurn { get; }

	int LimitPerTurn { get; }

	int TargetLimit { get; }

	int Duration { get; }

	bool RemoveOnDeath { get; }

	float ChanceOfTrigger { get; }

	bool UseAccuracy { get; }

	bool CheckChanceOnTrigger { get; }

	ConfigEnums.AbilityDurationType DurationType { get; }

	float Value { get; }

	bool StaticValue { get; }

	ConfigEnums.AbilityValueType ValueType { get; }

	bool ExtraSuppressCheck { get; }

	bool MirrorToOpposingSide { get; }

	bool IncreaseLimitWithoutTarget { get; }

	ConfigEnums.AbilityEffectQualityType EffectQuality { get; }

	string Name { get; }

	int ID { get; }

	ConfigEnums.AbilityType AbilityType { get; }

	string NameLocKey { get; }

	string ChangedProperty { get; set; }

	float GetValueForCardPropertyType(CardPropertyType type);

	string GetPropertyLocKey(string key);

	BigNumber GetEffectValue(BigNumber strength);
}
