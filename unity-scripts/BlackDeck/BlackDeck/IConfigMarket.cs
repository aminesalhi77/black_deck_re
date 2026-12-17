using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigMarket
{
	int GetRefreshPrice { get; }

	int GetRefreshTimeMinutes { get; }

	IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs { get; }

	IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs { get; }

	IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs { get; }

	IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<string, int> generatedLoot, IReadOnlyDictionary<string, int> buyCap);

	int GetPrice(string priceSelector);
}
