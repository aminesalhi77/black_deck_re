namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelProgressDungeon
{
	[CompilerGenerated]
	private long <Start>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <End>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <StartOverride>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <EndOverride>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private List<DataModelProgressDungeonStage> <Stages>k__BackingField; //Field offset: 0x30

	[JsonProperty("e")]
	public private long End
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("eo")]
	public private long EndOverride
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("l")]
	public private List<DataModelProgressDungeonStage> Stages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("s")]
	public private long Start
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("so")]
	public private long StartOverride
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelProgressDungeon() { }

	public DataModelProgressDungeon(DateTime start, DateTime end) { }

	public DataModelProgressDungeon(long start, long end, long startOverride, long endOverride, IEnumerable<DataModelProgressDungeonStage> stages) { }

	[CompilerGenerated]
	public long get_End() { }

	[CompilerGenerated]
	public long get_EndOverride() { }

	[CompilerGenerated]
	public List<DataModelProgressDungeonStage> get_Stages() { }

	[CompilerGenerated]
	public long get_Start() { }

	[CompilerGenerated]
	public long get_StartOverride() { }

	[CompilerGenerated]
	private void set_End(long value) { }

	[CompilerGenerated]
	private void set_EndOverride(long value) { }

	[CompilerGenerated]
	private void set_Stages(List<DataModelProgressDungeonStage> value) { }

	[CompilerGenerated]
	private void set_Start(long value) { }

	[CompilerGenerated]
	private void set_StartOverride(long value) { }

}

