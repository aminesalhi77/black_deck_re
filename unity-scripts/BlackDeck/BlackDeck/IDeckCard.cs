using System.Collections.Generic;

namespace BlackDeck;

public interface IDeckCard : ICardBase
{
	IDataModelCard DataDeckCard { get; }

	IConfigCard ConfigCard { get; }

	string Name { get; }

	string CardId { get; }

	int Level { get; }

	int Exp { get; }

	int Rank { get; }

	int Ascension { get; }

	bool IsOld { get; }

	bool IsFoil { get; }

	int FoilLevel { get; }

	string FQTN { get; }

	bool IsLeader { get; }

	bool IsGuildBoss { get; }

	bool InCage { get; }

	bool IsSupportFoil { get; }

	bool IsDead { get; }

	bool IsNotCollected { get; }

	IStageCardsConfig StageCardConfig { get; }

	ConfigEnums.BattleTeamType TeamType { get; }

	IDataModelArenaPlayer ArenaPlayer { get; }

	BigNumber Strength { get; }

	float CriticalChance { get; }

	float CriticalDamage { get; }

	float AntiCriticalChance { get; }

	float AntiCriticalDamage { get; }

	BigNumber Power { get; }

	BigNumber BaseStrength { get; }

	float BaseCriticalChance { get; }

	float BaseCriticalDamage { get; }

	float BaseAntiCriticalChance { get; }

	float BaseAntiCriticalDamage { get; }

	float TraitsAntiCriticalChance { get; }

	float TraitsAntiCriticalDamage { get; }

	BigNumber TraitsStrength { get; }

	BigNumber CardSkinsStrength { get; }

	float CardSkinsCriticalChance { get; }

	float CardSkinsCriticalDamage { get; }

	float CardSkinsAntiCriticalChance { get; }

	float CardSkinsAntiCriticalDamage { get; }

	float SkillsCriticalChance { get; }

	float SkillsCriticalDamage { get; }

	BigNumber ArtifactsStrength { get; }

	float ArtifactsCriticalChance { get; }

	float ArtifactsCriticalDamage { get; }

	double GlobalStrengthMultiply { get; }

	BigNumber TownHallStrength { get; }

	BigNumber ArenaStrength { get; }

	double NonEquipPower { get; }

	IConfigAscension AscensionModifiers { get; }

	ConfigEnums.RarityType RarityType { get; }

	ConfigEnums.CardClassType ClassType { get; }

	int RankBase { get; }

	ConfigEnums.CardTypes CardType { get; }

	string AttackTypeName { get; }

	ConfigEnums.AttackTypes AttackType { get; }

	ConfigEnums.AttackPattern AttackPattern { get; }

	int AttackTargetCount { get; }

	ConfigEnums.FractionType FractionType { get; }

	IReadOnlyList<IConfigAbilityBase> Abilities { get; }

	int MaxLevel { get; }

	bool IsMaxLevel { get; }

	bool IsMaxRank { get; }

	bool IsMaxAscension { get; }

	bool IsMaxFoil { get; }

	IReadOnlyList<string> Effects { get; }

	string EffectName { get; }

	float AbilityPowerPoints { get; }

	float ArtifactSetBonus { get; }

	bool IsGods { get; }

	ITribe? Tribe { get; }

	bool IsTrait { get; }

	int TraitLevel { get; }

	bool IsMaxTraitLevel { get; }

	bool IsAbilitiesWithoutAscensionCheck { get; }

	IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot);

	IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(ConfigEnums.AbilitySlot abilitySlot);

	int GetAbilityLevelBySlot(ConfigEnums.AbilitySlot slot);

	void SetAbilitiesWithoutAscensionCheck();

	string? GetSelectedSkinId();

	int GetAttachedCardSkinsCount();

	IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins();

	void UpdateStats();

	bool HasTag(string tag);
}
