namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ExtraSellPriceByRankAndLevelConfig
{
	[FromCsv("Rank")]
	[SerializeField]
	private int rank; //Field offset: 0x10
	[SerializeField]
	private List<ExtraSellPriceByLevelConfig> prices; //Field offset: 0x18

	public List<ExtraSellPriceByLevelConfig> Prices
	{
		 get { } //Length: 8
	}

	public int Rank
	{
		 get { } //Length: 8
	}

	public ExtraSellPriceByRankAndLevelConfig() { }

	public void Add(ExtraSellPriceByLevelConfig upgradePriceByLevelConfig) { }

	public List<ExtraSellPriceByLevelConfig> get_Prices() { }

	public int get_Rank() { }

}

