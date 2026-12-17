namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelOfferTrigger
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <trigger>k__BackingField; //Field offset: 0x18

	[JsonProperty("Id")]
	public private string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("trigger")]
	public private long trigger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelOfferTrigger() { }

	public DataModelOfferTrigger(string id, long ticks) { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	public long get_trigger() { }

	[CompilerGenerated]
	private void set_id(string value) { }

	[CompilerGenerated]
	private void set_trigger(long value) { }

}

