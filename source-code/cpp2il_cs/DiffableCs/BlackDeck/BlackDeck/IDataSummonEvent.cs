namespace BlackDeck;

[NullableContext(1)]
public interface IDataSummonEvent
{

	public string AbsStartDateStr
	{
		 get { } //Length: 0
	}

	public string BannerImageID
	{
		 get { } //Length: 0
	}

	public int CycleHrs
	{
		 get { } //Length: 0
	}

	public Color DescriptionColor
	{
		 get { } //Length: 0
	}

	public int DurationHrs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Double> GroupChances
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> GroupChancesID
	{
		 get { } //Length: 0
	}

	public string ID
	{
		 get { } //Length: 0
	}

	public string LocalizeKeyName
	{
		 get { } //Length: 0
	}

	public IDataPrice PriceX1
	{
		 get { } //Length: 0
	}

	public IDataPrice PriceX10
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonCard> SummonCard
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonItem> SummonWeights
	{
		 get { } //Length: 0
	}

	public string get_AbsStartDateStr() { }

	public string get_BannerImageID() { }

	public int get_CycleHrs() { }

	public Color get_DescriptionColor() { }

	public int get_DurationHrs() { }

	public IReadOnlyList<Double> get_GroupChances() { }

	public IReadOnlyList<String> get_GroupChancesID() { }

	public string get_ID() { }

	public string get_LocalizeKeyName() { }

	public IDataPrice get_PriceX1() { }

	public IDataPrice get_PriceX10() { }

	public IReadOnlyList<IDataSummonCard> get_SummonCard() { }

	public IReadOnlyList<IDataSummonItem> get_SummonWeights() { }

}

