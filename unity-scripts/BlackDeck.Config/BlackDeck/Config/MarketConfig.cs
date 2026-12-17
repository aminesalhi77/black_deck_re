using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MarketConfig", menuName = "ScriptableObject/Configs/MarketConfig")]
public class MarketConfig : BaseConfig, IConfigMarket, IAutoConfigurable
{
	[SerializeField]
	private MarketRefreshConfig refreshConfig;

	[SerializeField]
	private List<MarketSlotConfig> marketSlotsConfigs;

	[SerializeField]
	private List<MarketGenerationConfig> marketGenerationConfigs;

	[SerializeField]
	private List<MarketPriceSelectorConfig> priceSelectorConfigs;

	public int GetRefreshPrice => 0;

	public int GetRefreshTimeMinutes => 0;

	public IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs => null;

	public IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs => null;

	public IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs => null;

	public IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<string, int> generatedLoot, IReadOnlyDictionary<string, int> buyCap)
	{
		return null;
	}

	public int GetPrice(string priceSelector)
	{
		return 0;
	}

	private int GetRandomValue(List<int> weights)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
