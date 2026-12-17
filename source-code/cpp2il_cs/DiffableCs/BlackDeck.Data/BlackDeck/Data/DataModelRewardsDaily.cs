namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelRewardsDaily : DataModelBase, IDataModelRewardDaily
{
	[CompilerGenerated]
	private ObscuredInt <Day>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<DataModelItem> <Rewards>k__BackingField; //Field offset: 0x28

	[JsonIgnore]
	private override int BlackDeck.IDataModelRewardDaily.Day
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelRewardDaily.Rewards
	{
		private get { } //Length: 8
	}

	[JsonProperty("d")]
	public private ObscuredInt Day
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Day")]
	public int DayProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("r")]
	public private List<DataModelItem> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Rewards")]
	public List<DataModelItem> RewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelRewardsDaily() { }

	public DataModelRewardsDaily(int day, IEnumerable<DataModelItem> rewards) { }

	private override int BlackDeck.IDataModelRewardDaily.get_Day() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelRewardDaily.get_Rewards() { }

	[CompilerGenerated]
	public ObscuredInt get_Day() { }

	public int get_DayProto() { }

	[CompilerGenerated]
	public List<DataModelItem> get_Rewards() { }

	public List<DataModelItem> get_RewardsProto() { }

	[CompilerGenerated]
	private void set_Day(ObscuredInt value) { }

	public void set_DayProto(int value) { }

	[CompilerGenerated]
	private void set_Rewards(List<DataModelItem> value) { }

	public void set_RewardsProto(List<DataModelItem> value) { }

}

