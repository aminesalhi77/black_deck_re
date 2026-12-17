namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelRewardsDaily
{
	[CompilerGenerated]
	private int <Day>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<DataModelItem> <Rewards>k__BackingField; //Field offset: 0x18

	[JsonProperty("d")]
	public private int Day
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("r")]
	public private List<DataModelItem> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelRewardsDaily() { }

	public DataModelRewardsDaily(int day, IEnumerable<DataModelItem> rewards) { }

	[CompilerGenerated]
	public int get_Day() { }

	[CompilerGenerated]
	public List<DataModelItem> get_Rewards() { }

	[CompilerGenerated]
	private void set_Day(int value) { }

	[CompilerGenerated]
	private void set_Rewards(List<DataModelItem> value) { }

}

