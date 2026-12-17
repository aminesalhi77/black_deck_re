namespace BlackDeck.Data.V1192;

public sealed class DataOffersStateWeight
{
	[CompilerGenerated]
	private float <weight>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <triggerDate>k__BackingField; //Field offset: 0x18

	[JsonProperty("s")]
	public private long triggerDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("w")]
	public private float weight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	private DataOffersStateWeight() { }

	public DataOffersStateWeight(float weight, long triggerTicks) { }

	[CompilerGenerated]
	public long get_triggerDate() { }

	[CompilerGenerated]
	public float get_weight() { }

	[CompilerGenerated]
	private void set_triggerDate(long value) { }

	[CompilerGenerated]
	private void set_weight(float value) { }

}

