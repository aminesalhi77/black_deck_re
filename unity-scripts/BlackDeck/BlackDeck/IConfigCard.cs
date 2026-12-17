using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCard
{
	bool Complete { get; }

	string CardName { get; }

	string CardImage { get; }

	string CardImageUrl { get; }

	ConfigEnums.FractionType FractionType { get; }

	ConfigEnums.RarityType RarityType { get; }

	ConfigEnums.CardTypes CardType { get; }

	ConfigEnums.AttackTypes AttackType { get; }

	int AttackTargetCount { get; }

	ConfigEnums.AttackPattern AttackPattern { get; }

	ConfigEnums.CardClassType ClassType { get; }

	int PowerPoints { get; }

	int Strength { get; }

	float StrengthMod { get; }

	float Accuracy { get; }

	float SpellBlock { get; }

	float CriticalChance { get; }

	float CriticalDamage { get; }

	float AntiCriticalChance { get; }

	float AntiCriticalDamage { get; }

	int MaxResurrectionCount { get; }

	string GetLocalizedName { get; }

	IReadOnlyList<string> Tags { get; }

	IReadOnlyList<IAbilitiesObjects> AttackAbility { get; }

	IReadOnlyList<IAbilitiesObjects> PassiveAbility1 { get; }

	IReadOnlyList<IAbilitiesObjects> PassiveAbility2 { get; }

	IReadOnlyList<IAbilitiesObjects> LeaderAbility { get; }

	IReadOnlyList<IConfigAscension> AscensionInfo { get; }

	DateTime UnlockTime { get; }

	string Sources { get; }

	bool IsNew(DateTime currentTime);

	bool IsAvailable(DateTime currentTime);

	IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot, IConfig config);

	IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension);
}
