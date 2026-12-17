namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMarket
{

	public int GetRefreshPrice
	{
		 get { } //Length: 0
	}

	public int GetRefreshTimeMinutes
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs
	{
		 get { } //Length: 0
	}

	public int get_GetRefreshPrice() { }

	public int get_GetRefreshTimeMinutes() { }

	public IReadOnlyList<IConfigMarketGeneration> get_MarketGenerationConfigs() { }

	public IReadOnlyList<IConfigMarketSlot> get_MarketSlotsConfigs() { }

	public IReadOnlyList<IConfigMarketPriceSelector> get_PriceSelectorConfigs() { }

	public IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<String, Int32> generatedLoot, IReadOnlyDictionary<String, Int32> buyCap) { }

	public int GetPrice(string priceSelector) { }

}

