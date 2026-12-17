namespace BlackDeck.Data.V1192;

public sealed class DataModelOffersStatistics
{
	[CompilerGenerated]
	private long <time>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <value>k__BackingField; //Field offset: 0x18

	[JsonProperty("time")]
	public private long time
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("value")]
	public private int value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	private DataModelOffersStatistics() { }

	public DataModelOffersStatistics(long rawTicks, int value) { }

	[CompilerGenerated]
	public long get_time() { }

	[CompilerGenerated]
	public int get_value() { }

	[CompilerGenerated]
	private void set_time(long value) { }

	[CompilerGenerated]
	private void set_value(int value) { }

}

