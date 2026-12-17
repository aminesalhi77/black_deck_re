namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonItem
{

	public IReadOnlyList<String> Cards
	{
		 get { } //Length: 0
	}

	public float FirstCycleMultiplier
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ISummonIndex> IndexWeights
	{
		 get { } //Length: 0
	}

	public SummonRarityType Rarity
	{
		 get { } //Length: 0
	}

	public float WeightsSum
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_Cards() { }

	public float get_FirstCycleMultiplier() { }

	public IReadOnlyList<ISummonIndex> get_IndexWeights() { }

	public SummonRarityType get_Rarity() { }

	public float get_WeightsSum() { }

	public float GetChance() { }

	public int GetFirstCycleIndex(IGameRandom random) { }

	public int GetRandomIndex(IGameRandom random) { }

}

