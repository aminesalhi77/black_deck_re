namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class MarketGenerationConfig : IConfigMarketGeneration
{
	[FromCsv("%Generation")]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FormerlySerializedAs("minSLot")]
	[FromCsv("MinSlot")]
	[SerializeField]
	private int minSlot; //Field offset: 0x18
	[FromCsv("MaxSlot")]
	[SerializeField]
	private int maxSlot; //Field offset: 0x1C
	[FromCsv("Weight")]
	[SerializeField]
	private int weight; //Field offset: 0x20
	[FromCsv("IsUnique")]
	[SerializeField]
	private bool isUnique; //Field offset: 0x24
	[FromCsv("PriceSelector")]
	[SerializeField]
	private string priceSelector; //Field offset: 0x28
	[FormerlySerializedAs("generationCup")]
	[FromCsv("GenerationCap")]
	[SerializeField]
	private int generationCap; //Field offset: 0x30
	[FromCsv("MonthlyCap")]
	[SerializeField]
	private int monthlyCap; //Field offset: 0x34
	[SerializeField]
	private List<DataLootConfig> loot; //Field offset: 0x38

	private override int BlackDeck.IConfigMarketGeneration.GenerationCup
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMarketGeneration.Id
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigMarketGeneration.IsUnique
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigMarketGeneration.Loot
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMarketGeneration.MaxSlot
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMarketGeneration.MinSLot
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMarketGeneration.MonthlyCap
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMarketGeneration.PriceSelector
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMarketGeneration.Weight
	{
		private get { } //Length: 8
	}

	public MarketGenerationConfig(List<DataLootConfig> items) { }

	private override int BlackDeck.IConfigMarketGeneration.get_GenerationCup() { }

	private override string BlackDeck.IConfigMarketGeneration.get_Id() { }

	private override bool BlackDeck.IConfigMarketGeneration.get_IsUnique() { }

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigMarketGeneration.get_Loot() { }

	private override int BlackDeck.IConfigMarketGeneration.get_MaxSlot() { }

	private override int BlackDeck.IConfigMarketGeneration.get_MinSLot() { }

	private override int BlackDeck.IConfigMarketGeneration.get_MonthlyCap() { }

	private override string BlackDeck.IConfigMarketGeneration.get_PriceSelector() { }

	private override int BlackDeck.IConfigMarketGeneration.get_Weight() { }

}

