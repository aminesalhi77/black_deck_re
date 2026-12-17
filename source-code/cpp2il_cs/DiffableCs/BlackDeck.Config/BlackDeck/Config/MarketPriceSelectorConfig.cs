namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class MarketPriceSelectorConfig : IConfigMarketPriceSelector
{
	[FromCsv("%PriceSelectors")]
	[SerializeField]
	internal string id; //Field offset: 0x10
	[SerializeField]
	internal List<MarketPriceWeightConfig> priceInfo; //Field offset: 0x18

	private override string BlackDeck.IConfigMarketPriceSelector.Id
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigMarketPriceWeight> BlackDeck.IConfigMarketPriceSelector.PriceInfo
	{
		private get { } //Length: 8
	}

	public MarketPriceSelectorConfig(List<MarketPriceWeightConfig> priceInfo) { }

	private override string BlackDeck.IConfigMarketPriceSelector.get_Id() { }

	private override IReadOnlyList<IConfigMarketPriceWeight> BlackDeck.IConfigMarketPriceSelector.get_PriceInfo() { }

}

