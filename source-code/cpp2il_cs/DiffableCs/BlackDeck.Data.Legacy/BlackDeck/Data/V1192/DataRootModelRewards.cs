namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelRewards
{
	[CompilerGenerated]
	private List<DataModelRewardsDaily> <DailyRewards>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DataModelAdRewards <AdRewards>k__BackingField; //Field offset: 0x18

	[JsonProperty("AdRewards")]
	public private DataModelAdRewards AdRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("DailyRewards")]
	public private List<DataModelRewardsDaily> DailyRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelRewards() { }

	public DataRootModelRewards(IEnumerable<DataModelRewardsDaily> generateDailyRewards) { }

	[CompilerGenerated]
	public DataModelAdRewards get_AdRewards() { }

	[CompilerGenerated]
	public List<DataModelRewardsDaily> get_DailyRewards() { }

	[CompilerGenerated]
	private void set_AdRewards(DataModelAdRewards value) { }

	[CompilerGenerated]
	private void set_DailyRewards(List<DataModelRewardsDaily> value) { }

}

