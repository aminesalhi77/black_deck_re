namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelProgressCampaign
{
	[JsonProperty("t")]
	public int Status; //Field offset: 0x10
	[JsonProperty("s")]
	public int Starts; //Field offset: 0x14
	[CompilerGenerated]
	private List<Int32> <Wins>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<Int32> <Stars>k__BackingField; //Field offset: 0x20

	[JsonProperty("st")]
	public List<Int32> Stars
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("w")]
	public List<Int32> Wins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataModelProgressCampaign() { }

	[CompilerGenerated]
	public List<Int32> get_Stars() { }

	[CompilerGenerated]
	public List<Int32> get_Wins() { }

	[CompilerGenerated]
	public void set_Stars(List<Int32> value) { }

	[CompilerGenerated]
	public void set_Wins(List<Int32> value) { }

}

