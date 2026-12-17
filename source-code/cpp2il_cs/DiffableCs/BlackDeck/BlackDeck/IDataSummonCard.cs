namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonCard
{

	public IReadOnlyList<IConfigCard> Cards
	{
		 get { } //Length: 0
	}

	public SummonRarityType Rarity
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCard> get_Cards() { }

	public SummonRarityType get_Rarity() { }

}

