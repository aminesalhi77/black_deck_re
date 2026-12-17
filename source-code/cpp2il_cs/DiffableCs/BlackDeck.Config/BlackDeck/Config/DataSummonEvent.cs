namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataSummonEvent : IDataSummonEvent
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	[Space]
	private string absStartDateStr; //Field offset: 0x18
	[SerializeField]
	private int cycleHrs; //Field offset: 0x20
	[SerializeField]
	private int durationHrs; //Field offset: 0x24
	[SerializeField]
	[Space]
	private string localizeKeyName; //Field offset: 0x28
	[SerializeField]
	private string bannerImageID; //Field offset: 0x30
	[SerializeField]
	private Color descriptionColor; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<DataSummonCard> summonCard; //Field offset: 0x48
	[SerializeField]
	[Space]
	private List<DataSummonItem> summonWeights; //Field offset: 0x50
	[SerializeField]
	[Space]
	private DataPrice priceX1; //Field offset: 0x58
	[SerializeField]
	private DataPrice priceX10; //Field offset: 0x60
	[SerializeField]
	[Space]
	private List<Double> groupChances; //Field offset: 0x68
	[SerializeField]
	private List<String> groupChancesID; //Field offset: 0x70

	public override string AbsStartDateStr
	{
		 get { } //Length: 8
	}

	public override string BannerImageID
	{
		 get { } //Length: 8
	}

	public override int CycleHrs
	{
		 get { } //Length: 8
	}

	public override Color DescriptionColor
	{
		 get { } //Length: 12
	}

	public override int DurationHrs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Double> GroupChances
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> GroupChancesID
	{
		 get { } //Length: 8
	}

	public override string ID
	{
		 get { } //Length: 8
	}

	public override string LocalizeKeyName
	{
		 get { } //Length: 8
	}

	public override IDataPrice PriceX1
	{
		 get { } //Length: 8
	}

	public override IDataPrice PriceX10
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataSummonCard> SummonCard
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataSummonItem> SummonWeights
	{
		 get { } //Length: 8
	}

	public DataSummonEvent(string id, string absStartDateStr, int cycleHrs, int durationHrs, string localizeKeyName, string bannerImageID, Color descriptionColor, List<DataSummonCard> summonCard, List<DataSummonItem> summonWeights, DataPrice priceX1, DataPrice priceX10, List<Double> groupChances, List<String> groupChancesID) { }

	public override string get_AbsStartDateStr() { }

	public override string get_BannerImageID() { }

	public override int get_CycleHrs() { }

	public override Color get_DescriptionColor() { }

	public override int get_DurationHrs() { }

	public override IReadOnlyList<Double> get_GroupChances() { }

	public override IReadOnlyList<String> get_GroupChancesID() { }

	public override string get_ID() { }

	public override string get_LocalizeKeyName() { }

	public override IDataPrice get_PriceX1() { }

	public override IDataPrice get_PriceX10() { }

	public override IReadOnlyList<IDataSummonCard> get_SummonCard() { }

	public override IReadOnlyList<IDataSummonItem> get_SummonWeights() { }

}

