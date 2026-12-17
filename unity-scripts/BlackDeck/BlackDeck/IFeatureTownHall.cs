using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureTownHall : IFeature
{
	event Action<ConfigEnums.FractionType> OnTownHallUpgraded;

	bool IsLock();

	int GetCurrentLevel(ConfigEnums.FractionType fractionType);

	int GetCurrentBonus(ConfigEnums.FractionType fractionType);

	bool IsMaxLevel(ConfigEnums.FractionType fractionType);

	int GetNextLevelBonus(ConfigEnums.FractionType fractionType);

	UniTask UpgradeTownHall(ConfigEnums.FractionType fractionType, bool altPrice);

	string GetUpgradePriceString(ConfigEnums.FractionType fractionType, bool altPrice);

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetUpgradePrice(ConfigEnums.FractionType fractionType, bool altPrice);

	bool IsCanBuyUpgrade(ConfigEnums.FractionType fractionType, bool altPrice);

	ConfigEnums.ResourceType GetResourceTypeForUpgrade(ConfigEnums.FractionType fractionType);

	bool IsCanShowAltPrice(ConfigEnums.FractionType fractionType);

	int GetAlertsCount();
}
