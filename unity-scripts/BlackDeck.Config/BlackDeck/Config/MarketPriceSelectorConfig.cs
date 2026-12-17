using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class MarketPriceSelectorConfig : IConfigMarketPriceSelector
{
	[FromCsv("%PriceSelectors")]
	[SerializeField]
	internal string id;

	[SerializeField]
	internal List<MarketPriceWeightConfig> priceInfo;

	string IConfigMarketPriceSelector.Id => null;

	IReadOnlyList<IConfigMarketPriceWeight> IConfigMarketPriceSelector.PriceInfo => null;

	public MarketPriceSelectorConfig(List<MarketPriceWeightConfig> priceInfo)
	{
	}
}
