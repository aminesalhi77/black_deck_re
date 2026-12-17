namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MarketConfig", menuName = "ScriptableObject/Configs/MarketConfig")]
[Nullable(0)]
[NullableContext(1)]
public class MarketConfig : BaseConfig, IConfigMarket, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string priceSelector; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal bool <GetPrice>b__0(MarketPriceSelectorConfig x) { }

	}

	[SerializeField]
	private MarketRefreshConfig refreshConfig; //Field offset: 0x18
	[SerializeField]
	private List<MarketSlotConfig> marketSlotsConfigs; //Field offset: 0x20
	[SerializeField]
	private List<MarketGenerationConfig> marketGenerationConfigs; //Field offset: 0x28
	[SerializeField]
	private List<MarketPriceSelectorConfig> priceSelectorConfigs; //Field offset: 0x30

	public override int GetRefreshPrice
	{
		 get { } //Length: 28
	}

	public override int GetRefreshTimeMinutes
	{
		 get { } //Length: 28
	}

	public override IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs
	{
		 get { } //Length: 8
	}

	public MarketConfig() { }

	public override int get_GetRefreshPrice() { }

	public override int get_GetRefreshTimeMinutes() { }

	public override IReadOnlyList<IConfigMarketGeneration> get_MarketGenerationConfigs() { }

	public override IReadOnlyList<IConfigMarketSlot> get_MarketSlotsConfigs() { }

	public override IReadOnlyList<IConfigMarketPriceSelector> get_PriceSelectorConfigs() { }

	public override IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<String, Int32> generatedLoot, IReadOnlyDictionary<String, Int32> buyCap) { }

	public override int GetPrice(string priceSelector) { }

	private int GetRandomValue(List<Int32> weights) { }

	public override void UpdateConfig(bool strict) { }

}

