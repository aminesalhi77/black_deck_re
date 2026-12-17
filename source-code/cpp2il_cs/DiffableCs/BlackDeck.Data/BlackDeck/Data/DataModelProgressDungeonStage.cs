namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelProgressDungeonStage : DataModelBase, IDataModelProgressDungeonStage
{
	[CompilerGenerated]
	private ObscuredInt <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <Starts>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private List<ObscuredInt> <Wins>k__BackingField; //Field offset: 0x38

	[JsonIgnore]
	private override int BlackDeck.IDataModelProgressDungeonStage.Starts
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelProgressDungeonStage.Status
	{
		private get { } //Length: 48
	}

	[JsonProperty("s")]
	public internal ObscuredInt Starts
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Starts")]
	public int StartsProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("t")]
	public internal ObscuredInt Status
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Status")]
	public int StatusProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("w")]
	public internal List<ObscuredInt> Wins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Wins")]
	public IList<Int32> WinsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonConstructor]
	public DataModelProgressDungeonStage() { }

	public DataModelProgressDungeonStage(int status) { }

	public DataModelProgressDungeonStage(int status, int starts, IEnumerable<ObscuredInt> wins) { }

	private override int BlackDeck.IDataModelProgressDungeonStage.get_Starts() { }

	private override int BlackDeck.IDataModelProgressDungeonStage.get_Status() { }

	private override int BlackDeck.IDataModelProgressDungeonStage.GetWins(int difficult) { }

	[CompilerGenerated]
	public ObscuredInt get_Starts() { }

	public int get_StartsProto() { }

	[CompilerGenerated]
	public ObscuredInt get_Status() { }

	public int get_StatusProto() { }

	[CompilerGenerated]
	public List<ObscuredInt> get_Wins() { }

	public IList<Int32> get_WinsProto() { }

	[CompilerGenerated]
	internal void set_Starts(ObscuredInt value) { }

	public void set_StartsProto(int value) { }

	[CompilerGenerated]
	internal void set_Status(ObscuredInt value) { }

	public void set_StatusProto(int value) { }

	[CompilerGenerated]
	internal void set_Wins(List<ObscuredInt> value) { }

	public void set_WinsProto(IList<Int32> value) { }

}

