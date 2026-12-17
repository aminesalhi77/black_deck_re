namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelBotsState : DataModelBase, IDataModelBotsState
{
	[CompilerGenerated]
	private ObscuredLong <CalculatedTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <LastScreenOpenedPoints>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private List<DataModelLiveOpsBot> <Bots>k__BackingField; //Field offset: 0x50

	[JsonIgnore]
	private override IReadOnlyList<ILiveOpsEntity> BlackDeck.IDataModelBotsState.Bots
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelBotsState.CalculatedTime
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelBotsState.LastScreenOpenedPoints
	{
		private get { } //Length: 48
	}

	[JsonProperty("b")]
	public internal List<DataModelLiveOpsBot> Bots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Bots")]
	public List<DataModelLiveOpsBot> BotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("t")]
	public internal ObscuredLong CalculatedTime
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "CalculatedTime")]
	public long CalculatedTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonProperty("p")]
	public internal ObscuredInt LastScreenOpenedPoints
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "LastScreenOpenedPoints")]
	public int LastScreenOpenedPointsProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelBotsState() { }

	private override IReadOnlyList<ILiveOpsEntity> BlackDeck.IDataModelBotsState.get_Bots() { }

	private override long BlackDeck.IDataModelBotsState.get_CalculatedTime() { }

	private override int BlackDeck.IDataModelBotsState.get_LastScreenOpenedPoints() { }

	[CompilerGenerated]
	public List<DataModelLiveOpsBot> get_Bots() { }

	public List<DataModelLiveOpsBot> get_BotsProto() { }

	[CompilerGenerated]
	public ObscuredLong get_CalculatedTime() { }

	public long get_CalculatedTimeProto() { }

	[CompilerGenerated]
	public ObscuredInt get_LastScreenOpenedPoints() { }

	public int get_LastScreenOpenedPointsProto() { }

	[CompilerGenerated]
	internal void set_Bots(List<DataModelLiveOpsBot> value) { }

	public void set_BotsProto(List<DataModelLiveOpsBot> value) { }

	[CompilerGenerated]
	internal void set_CalculatedTime(ObscuredLong value) { }

	public void set_CalculatedTimeProto(long value) { }

	[CompilerGenerated]
	internal void set_LastScreenOpenedPoints(ObscuredInt value) { }

	public void set_LastScreenOpenedPointsProto(int value) { }

}

