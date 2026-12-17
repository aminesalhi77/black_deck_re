namespace BlackDeck;

[NullableContext(1)]
public interface IConfigMarketGeneration
{

	public int GenerationCup
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsUnique
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Loot
	{
		 get { } //Length: 0
	}

	public int MaxSlot
	{
		 get { } //Length: 0
	}

	public int MinSLot
	{
		 get { } //Length: 0
	}

	public int MonthlyCap
	{
		 get { } //Length: 0
	}

	public string PriceSelector
	{
		 get { } //Length: 0
	}

	public int Weight
	{
		 get { } //Length: 0
	}

	public int get_GenerationCup() { }

	public string get_Id() { }

	public bool get_IsUnique() { }

	public IReadOnlyList<IDataLootConfig> get_Loot() { }

	public int get_MaxSlot() { }

	public int get_MinSLot() { }

	public int get_MonthlyCap() { }

	public string get_PriceSelector() { }

	public int get_Weight() { }

}

