namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelProgressDungeonStage
{
	[CompilerGenerated]
	private int <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Starts>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private List<Int32> <Wins>k__BackingField; //Field offset: 0x18

	[JsonProperty("s")]
	public private int Starts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("t")]
	public private int Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("w")]
	public private List<Int32> Wins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelProgressDungeonStage() { }

	public DataModelProgressDungeonStage(int status) { }

	public DataModelProgressDungeonStage(int status, int starts, IEnumerable<Int32> wins) { }

	[CompilerGenerated]
	public int get_Starts() { }

	[CompilerGenerated]
	public int get_Status() { }

	[CompilerGenerated]
	public List<Int32> get_Wins() { }

	[CompilerGenerated]
	private void set_Starts(int value) { }

	[CompilerGenerated]
	private void set_Status(int value) { }

	[CompilerGenerated]
	private void set_Wins(List<Int32> value) { }

}

