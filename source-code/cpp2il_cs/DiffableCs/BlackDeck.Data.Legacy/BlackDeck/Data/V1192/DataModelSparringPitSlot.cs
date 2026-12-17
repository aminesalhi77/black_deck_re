namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelSparringPitSlot
{
	[CompilerGenerated]
	private int <level>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <cardId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <timer>k__BackingField; //Field offset: 0x20

	[JsonProperty("cardId")]
	public string cardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("level")]
	public int level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("timer")]
	public long timer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelSparringPitSlot() { }

	[CompilerGenerated]
	public string get_cardId() { }

	[CompilerGenerated]
	public int get_level() { }

	[CompilerGenerated]
	public long get_timer() { }

	[CompilerGenerated]
	public void set_cardId(string value) { }

	[CompilerGenerated]
	public void set_level(int value) { }

	[CompilerGenerated]
	public void set_timer(long value) { }

}

