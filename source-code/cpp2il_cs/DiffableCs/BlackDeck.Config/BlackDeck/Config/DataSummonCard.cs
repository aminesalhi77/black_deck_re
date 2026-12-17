namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class DataSummonCard : IDataSummonCard
{
	[SerializeField]
	private SummonRarityType rarity; //Field offset: 0x10
	[SerializeField]
	private List<CardConfig> cards; //Field offset: 0x18

	public override IReadOnlyList<IConfigCard> Cards
	{
		 get { } //Length: 8
	}

	public override SummonRarityType Rarity
	{
		 get { } //Length: 8
	}

	public DataSummonCard(SummonRarityType rarity, List<CardConfig> cards) { }

	public override IReadOnlyList<IConfigCard> get_Cards() { }

	public override SummonRarityType get_Rarity() { }

}

