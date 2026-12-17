namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelArenaInfo : DataRootModelBase, IDataModelArenaInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelArenaLog, Boolean> <>9__18_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelArenaLog, Boolean> <>9__18_1; //Field offset: 0x10
		[Nullable(0)]
		public static Comparison<DataModelArenaLog> <>9__18_2; //Field offset: 0x18
		[Nullable(0)]
		public static Comparison<DataModelArenaLog> <>9__18_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <AddLog>b__18_0(DataModelArenaLog log) { }

		[NullableContext(0)]
		internal bool <AddLog>b__18_1(DataModelArenaLog log) { }

		[NullableContext(0)]
		internal int <AddLog>b__18_2(DataModelArenaLog log0, DataModelArenaLog log1) { }

		[NullableContext(0)]
		internal int <AddLog>b__18_3(DataModelArenaLog log0, DataModelArenaLog log1) { }

	}

	[JsonProperty("Logs")]
	public List<DataModelArenaLog> logs; //Field offset: 0x10
	[JsonProperty("Enemies")]
	public List<DataModelArenaPlayer> enemies; //Field offset: 0x18
	[JsonProperty("AlertCount")]
	public int alertCount; //Field offset: 0x20

	[JsonIgnore]
	[ProtoMember(3, Name = "alertCount")]
	public int alertCountProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelArenaPlayer> BlackDeck.IDataModelArenaInfo.Enemies
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelArenaLog> BlackDeck.IDataModelArenaInfo.Logs
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "enemies")]
	public List<DataModelArenaPlayer> enemiesProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "logs")]
	public List<DataModelArenaLog> logsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelArenaInfo() { }

	public void AddLog(DataModelArenaLog logAdd, Dictionary<String, NetworkGuildInfo> guildsInfo) { }

	private override IReadOnlyList<IDataModelArenaPlayer> BlackDeck.IDataModelArenaInfo.get_Enemies() { }

	private override IReadOnlyList<IDataModelArenaLog> BlackDeck.IDataModelArenaInfo.get_Logs() { }

	public int get_alertCountProto() { }

	public List<DataModelArenaPlayer> get_enemiesProto() { }

	public List<DataModelArenaLog> get_logsProto() { }

	public bool IsLogContains(DataModelArenaLog log) { }

	public void RemoveLogs(Func<IDataModelArenaLog, Boolean> predicate) { }

	public void RemoveLogsAll(Predicate<IDataModelArenaLog> predicate) { }

	public void set_alertCountProto(int value) { }

	public void set_enemiesProto(List<DataModelArenaPlayer> value) { }

	public void set_logsProto(List<DataModelArenaLog> value) { }

	public void UpdateLogGuildInfo(string playerId, NetworkGuildInfo guildInfo) { }

}

