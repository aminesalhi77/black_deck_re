namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class UpgradePriceByRankAndLevelConfig
{
	[FromCsv("Rank")]
	[SerializeField]
	private int rank; //Field offset: 0x10
	[SerializeField]
	private List<UpgradePriceByLevelConfig> prices; //Field offset: 0x18

	public List<UpgradePriceByLevelConfig> Prices
	{
		 get { } //Length: 8
	}

	public int Rank
	{
		 get { } //Length: 8
	}

	public UpgradePriceByRankAndLevelConfig() { }

	public void Add(UpgradePriceByLevelConfig upgradePriceByLevelConfig) { }

	public List<UpgradePriceByLevelConfig> get_Prices() { }

	public int get_Rank() { }

}

