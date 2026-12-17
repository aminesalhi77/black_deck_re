using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigMain
{
	int DeckSyncDelay { get; }

	bool ActiveOnPay { get; }

	bool ActiveOnLink { get; }

	bool ActiveOnArena { get; }

	IReadOnlyList<string> Units { get; }

	IReadOnlyList<ConfigEnums.ResourceType> PossibleLootArena { get; }

	IReadOnlyList<ConfigEnums.ResourceType> PossibleLootDungeons { get; }

	IReadOnlyList<string> PossibleLootDungeonsCustom { get; }

	IReadOnlyList<string> PossibleLootTowerCustom { get; }

	bool UseLegacyGetProfileLogic { get; }

	int ChangeNamePrice { get; }

	int MinNameCharacters { get; }

	int MaxNameCharacters { get; }

	int MaxStaminaArena { get; }

	int RegenerationSkipTicketsCount { get; }

	float XPBoostProc { get; }

	int StartCoins { get; }

	int SkipCraftGems { get; }

	float TowerCloseDelay { get; }

	float TowerSkipDelay { get; }

	float MaxDynamicPowerShift { get; }

	float StrengthMultiplier { get; }

	float StrengthMultiplierEpic { get; }

	float StrengthMultiplierLegendary { get; }

	bool StaminaCanOverflow { get; }

	int StaminaRegenBaseValue { get; }

	int StaminaArenaRegenBaseValue { get; }

	int FreeCommonChipRegenBaseValue { get; }

	int TowerStaminaRegenBaseValue { get; }

	int ArenaFreeRefreshBaseValue { get; }

	int FortuneSpinRefreshBaseValue { get; }

	int MaxUnitsSlots { get; }

	int MaxHeroesSlots { get; }

	int AutoplayAvailableStartChapter { get; }

	int ActiveDaysHistoryLength { get; }

	float ModifierA { get; }

	float ModifierB { get; }

	float ModifierC { get; }

	float EvolutionRatio { get; }

	string SupportMail { get; }

	string SubjectMail { get; }

	IDataPrice TowerPriceData { get; }

	Color MissionOpenColor { get; }

	Color MissionCompleteColor { get; }

	Color MissionPreview { get; }

	IReadOnlyList<Color> RarityColors { get; }

	ConfigEnums.CardInfoPage CodexWindow { get; }

	ConfigEnums.CardInfoPage SummonWindow { get; }

	ConfigEnums.CardInfoPage LiveOpsRewardWindow { get; }

	ConfigEnums.CardInfoPage OfferWindow { get; }

	ConfigEnums.CardInfoPage FragmentWindow { get; }

	ConfigEnums.CardInfoPage PossibleLoot { get; }

	ConfigEnums.CardInfoPage ReceivedLoot { get; }

	ConfigEnums.CardInfoPage SummonResult { get; }

	ConfigEnums.CardInfoPage GuildWindow { get; }

	int MaxDungeonsAllEnergy { get; }

	int MaxDungeonsFactionEnergy { get; }

	IDataRedirect RedirectData(ConfigEnums.RedirectZone zone);

	Color GetColor(ConfigEnums.ColorType colorType);

	Color GetSkillColor(ConfigEnums.AbilityRarityType abilityRarityType);

	DateTime GetGroupUpdateTime(string tag);
}
