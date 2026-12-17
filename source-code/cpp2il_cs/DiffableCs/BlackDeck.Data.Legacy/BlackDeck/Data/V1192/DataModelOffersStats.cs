namespace BlackDeck.Data.V1192;

public sealed class DataModelOffersStats
{
	[CompilerGenerated]
	private int <missed>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <bought>k__BackingField; //Field offset: 0x14

	[JsonProperty("bought")]
	public private int bought
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("missed")]
	public private int missed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelOffersStats() { }

	public DataModelOffersStats(int bought, int missed) { }

	[CompilerGenerated]
	public int get_bought() { }

	[CompilerGenerated]
	public int get_missed() { }

	[CompilerGenerated]
	private void set_bought(int value) { }

	[CompilerGenerated]
	private void set_missed(int value) { }

}

