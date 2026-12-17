namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelRewards : DataRootModelBase
{
	[CompilerGenerated]
	private List<DataModelRewardsDaily> <DailyRewards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DataModelAdRewards <AdRewards>k__BackingField; //Field offset: 0x18
	[JsonProperty("CurrentDailyRewardDay")]
	public ObscuredInt CurrentDailyRewardDay; //Field offset: 0x20

	[JsonProperty("AdRewards")]
	public private DataModelAdRewards AdRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "AdRewards")]
	public DataModelAdRewards AdRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "CurrentDailyRewardDay")]
	public int CurrentDailyRewardDayProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("DailyRewards")]
	public private List<DataModelRewardsDaily> DailyRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "DailyRewards")]
	public List<DataModelRewardsDaily> DailyRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelRewards() { }

	public DataRootModelRewards(IEnumerable<DataModelRewardsDaily> generateDailyRewards) { }

	[CompilerGenerated]
	public DataModelAdRewards get_AdRewards() { }

	public DataModelAdRewards get_AdRewardsProto() { }

	public int get_CurrentDailyRewardDayProto() { }

	[CompilerGenerated]
	public List<DataModelRewardsDaily> get_DailyRewards() { }

	public List<DataModelRewardsDaily> get_DailyRewardsProto() { }

	[CompilerGenerated]
	private void set_AdRewards(DataModelAdRewards value) { }

	public void set_AdRewardsProto(DataModelAdRewards value) { }

	public void set_CurrentDailyRewardDayProto(int value) { }

	[CompilerGenerated]
	private void set_DailyRewards(List<DataModelRewardsDaily> value) { }

	public void set_DailyRewardsProto(List<DataModelRewardsDaily> value) { }

	internal void Update(IReadOnlyList<DataModelRewardsDaily> rewardsDailies) { }

}

