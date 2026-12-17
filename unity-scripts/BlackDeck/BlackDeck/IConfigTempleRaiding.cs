using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTempleRaiding
{
	string ShopCategory { get; }

	string CurrencyCategory { get; }

	ConfigEnums.ResourceType Currency { get; }

	IReadOnlyList<IConfigTempleRaidingStage> Stages { get; }

	string RandomLootPackage { get; }

	float RandomLootDropRate { get; }

	int StartCurrencyValue { get; }

	ConfigEnums.ResourceType CompensationCurrency { get; }

	float CompensationRate { get; }
}
