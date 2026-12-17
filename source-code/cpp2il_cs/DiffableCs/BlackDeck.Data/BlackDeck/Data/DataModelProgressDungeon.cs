namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelProgressDungeon : DataModelBase, IDataModelProgressDungeon
{
	[CompilerGenerated]
	private ObscuredLong <Start>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredLong <End>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ObscuredLong <StartOverride>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ObscuredLong <EndOverride>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private List<DataModelProgressDungeonStage> <Stages>k__BackingField; //Field offset: 0xB0

	private override DateTime BlackDeck.IDataModelProgressDungeon.End
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<IDataModelProgressDungeonStage> BlackDeck.IDataModelProgressDungeon.Stages
	{
		private get { } //Length: 8
	}

	private override DateTime BlackDeck.IDataModelProgressDungeon.Start
	{
		private get { } //Length: 4
	}

	[JsonProperty("e")]
	public internal ObscuredLong End
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonProperty("eo")]
	public internal ObscuredLong EndOverride
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "EndOverride")]
	public long EndOverrideProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "End")]
	public long EndProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonProperty("l")]
	public internal List<DataModelProgressDungeonStage> Stages
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "Stages")]
	public List<DataModelProgressDungeonStage> StagesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("s")]
	public internal ObscuredLong Start
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonProperty("so")]
	public internal ObscuredLong StartOverride
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "StartOverride")]
	public long StartOverrideProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Start")]
	public long StartProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	public DataModelProgressDungeon() { }

	public DataModelProgressDungeon(long start, long end, long startOverride, long endOverride, IEnumerable<DataModelProgressDungeonStage> stages) { }

	public DataModelProgressDungeon(DateTime start, DateTime end) { }

	private override DateTime BlackDeck.IDataModelProgressDungeon.get_End() { }

	private override IReadOnlyList<IDataModelProgressDungeonStage> BlackDeck.IDataModelProgressDungeon.get_Stages() { }

	private override DateTime BlackDeck.IDataModelProgressDungeon.get_Start() { }

	[CompilerGenerated]
	public ObscuredLong get_End() { }

	[CompilerGenerated]
	public ObscuredLong get_EndOverride() { }

	public long get_EndOverrideProto() { }

	public long get_EndProto() { }

	[CompilerGenerated]
	public List<DataModelProgressDungeonStage> get_Stages() { }

	public List<DataModelProgressDungeonStage> get_StagesProto() { }

	[CompilerGenerated]
	public ObscuredLong get_Start() { }

	[CompilerGenerated]
	public ObscuredLong get_StartOverride() { }

	public long get_StartOverrideProto() { }

	public long get_StartProto() { }

	private DateTime GetEndTime() { }

	private DateTime GetStartTime() { }

	[CompilerGenerated]
	internal void set_End(ObscuredLong value) { }

	[CompilerGenerated]
	internal void set_EndOverride(ObscuredLong value) { }

	public void set_EndOverrideProto(long value) { }

	public void set_EndProto(long value) { }

	[CompilerGenerated]
	internal void set_Stages(List<DataModelProgressDungeonStage> value) { }

	public void set_StagesProto(List<DataModelProgressDungeonStage> value) { }

	[CompilerGenerated]
	internal void set_Start(ObscuredLong value) { }

	[CompilerGenerated]
	internal void set_StartOverride(ObscuredLong value) { }

	public void set_StartOverrideProto(long value) { }

	public void set_StartProto(long value) { }

}

