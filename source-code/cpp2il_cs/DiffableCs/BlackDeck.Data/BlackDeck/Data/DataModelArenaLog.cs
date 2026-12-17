namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelArenaLog : DataModelBase, IDataModelArenaLog
{
	[JsonProperty("Type")]
	internal DataArenaLogType type; //Field offset: 0x10
	[JsonProperty("IsWin")]
	internal ObscuredBool isWin; //Field offset: 0x14
	[JsonProperty("CupsDelta")]
	internal ObscuredInt cupsDelta; //Field offset: 0x20
	[JsonProperty("Enemy")]
	internal DataModelArenaPlayer enemy; //Field offset: 0x38
	[JsonProperty("GuildInfo")]
	internal DataModelArenaGuildInfo guildInfo; //Field offset: 0x40
	[JsonProperty("Time")]
	internal ObscuredLong time; //Field offset: 0x48
	[Nullable(2)]
	private NetworkGuildInfo _guildInfo; //Field offset: 0x70
	[Nullable(2)]
	private DataModelArenaGuildInfo _oldGuildInfo; //Field offset: 0x78

	[JsonIgnore]
	private override int BlackDeck.IDataModelArenaLog.CupsDelta
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IDataModelArenaPlayer BlackDeck.IDataModelArenaLog.Enemy
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override NetworkGuildInfo BlackDeck.IDataModelArenaLog.GuildInfo
	{
		private get { } //Length: 160
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelArenaLog.IsWin
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataModelArenaLog.Time
	{
		private get { } //Length: 180
	}

	[JsonIgnore]
	private override DataArenaLogType BlackDeck.IDataModelArenaLog.Type
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "cupsDelta")]
	public int cupsDeltaProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "enemy")]
	public DataModelArenaPlayer enemyProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "guildInfo")]
	public DataModelArenaGuildInfo guildInfoProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "isWin")]
	public bool isWinProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "time")]
	public long timeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "type")]
	public int typeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelArenaLog() { }

	private override int BlackDeck.IDataModelArenaLog.get_CupsDelta() { }

	private override IDataModelArenaPlayer BlackDeck.IDataModelArenaLog.get_Enemy() { }

	private override NetworkGuildInfo BlackDeck.IDataModelArenaLog.get_GuildInfo() { }

	private override bool BlackDeck.IDataModelArenaLog.get_IsWin() { }

	private override DateTime BlackDeck.IDataModelArenaLog.get_Time() { }

	private override DataArenaLogType BlackDeck.IDataModelArenaLog.get_Type() { }

	public int get_cupsDeltaProto() { }

	public DataModelArenaPlayer get_enemyProto() { }

	public DataModelArenaGuildInfo get_guildInfoProto() { }

	public bool get_isWinProto() { }

	public long get_timeProto() { }

	public int get_typeProto() { }

	public bool IsEquals(DataModelArenaLog other) { }

	public void set_cupsDeltaProto(int value) { }

	public void set_enemyProto(DataModelArenaPlayer value) { }

	public void set_guildInfoProto(DataModelArenaGuildInfo value) { }

	public void set_isWinProto(bool value) { }

	public void set_timeProto(long value) { }

	public void set_typeProto(int value) { }

	public virtual string ToString() { }

	public void UpdateGuildInfo(NetworkGuildInfo newGuildInfo) { }

}

