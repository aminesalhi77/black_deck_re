using System;
using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public interface IFeatureSummon : IFeature
{
	bool Is3DChip { get; }

	bool CanPurchaseChipsViaGems { get; }

	event Action<IDataEventSummon> OnSummon;

	IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "");

	void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false);

	string GetRarityStringColor(ConfigEnums.RarityType rarity);

	IDataSummonPanelConfig GetSummonPanelConfig(string summonType);

	IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity);

	string GetSummonChipCurrency(string summonType);

	int GetChipPrice(string summonType);

	int GetSummonPrice(string summonType);

	int GetSummonPrice10(string summonType);

	int GetSummonPriceCustom(string summonType, int gemCount);

	bool CheckSummonPrice(string summonType, bool isPriceGem, int amount);

	bool CheckSummonPrice10(string summonType);

	bool CheckSummonChipPrice(string summonType, int amount);

	string GetRarityName(ConfigEnums.SummonRarityType rarity);

	IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType);

	Dictionary<ConfigEnums.SummonRarityType, float> GetSummonDropRates(string summonType);

	IReadOnlyDictionary<ConfigEnums.SummonRarityType, float> GetRawSummonDropRates(string summonType);

	Dictionary<ConfigEnums.SummonRarityType, float> GetMultipliedSummonDropRates(string summonType);

	ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType);
}
