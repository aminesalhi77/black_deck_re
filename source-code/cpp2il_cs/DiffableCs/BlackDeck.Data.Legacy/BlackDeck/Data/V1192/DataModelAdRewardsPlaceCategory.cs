namespace BlackDeck.Data.V1192;

public class DataModelAdRewardsPlaceCategory
{
	[CompilerGenerated]
	private int <DayCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <ConsecutiveCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private long <CooldownTime>k__BackingField; //Field offset: 0x18

	[JsonProperty("c1")]
	public private int ConsecutiveCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("t")]
	public private long CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("c")]
	public private int DayCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelAdRewardsPlaceCategory() { }

	[CompilerGenerated]
	public int get_ConsecutiveCount() { }

	[CompilerGenerated]
	public long get_CooldownTime() { }

	[CompilerGenerated]
	public int get_DayCount() { }

	[CompilerGenerated]
	private void set_ConsecutiveCount(int value) { }

	[CompilerGenerated]
	private void set_CooldownTime(long value) { }

	[CompilerGenerated]
	private void set_DayCount(int value) { }

}

