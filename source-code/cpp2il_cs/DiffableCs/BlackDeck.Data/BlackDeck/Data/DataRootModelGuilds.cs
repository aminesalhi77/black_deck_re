namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelGuilds : DataRootModelBase, IDataModelGuilds
{
	[JsonProperty("ifg")]
	internal ObscuredBool isFirstGuild; //Field offset: 0x10
	[JsonProperty("gi")]
	internal ObscuredString guildId; //Field offset: 0x20
	[JsonProperty("gr")]
	internal GuildRole guildRole; //Field offset: 0x28
	[JsonProperty("ilsa")]
	internal ObscuredBool isLegendarySundayActive; //Field offset: 0x2C
	[JsonProperty("issjp")]
	internal ObscuredBool isShowJoinedPopUp; //Field offset: 0x38
	[JsonProperty("isskp")]
	internal ObscuredBool isShowKickedPopUp; //Field offset: 0x44
	[JsonProperty("gl")]
	internal ObscuredInt guildLevel; //Field offset: 0x50
	[JsonProperty("jgl")]
	internal ObscuredInt joinGuildLevel; //Field offset: 0x64
	[JsonProperty("iqna")]
	internal ObscuredBool isQuestsNewAlert; //Field offset: 0x78
	[JsonProperty("lr")]
	public Dictionary<Int32, Boolean> levelRewards; //Field offset: 0x88

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuilds.GuildId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuilds.GuildLevel
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override GuildRole BlackDeck.IDataModelGuilds.GuildRole
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuilds.IsLegendarySundayActive
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuilds.IsQuestsNewAlert
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuilds.IsShowJoinedPopUp
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuilds.IsShowKickedPopUp
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuilds.JoinGuildLevel
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<Int32, Boolean> BlackDeck.IDataModelGuilds.LevelRewards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "guildId")]
	public string guildIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "guildLevel")]
	public int guildLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "guildRole")]
	public int guildRoleProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "isFirstGuild")]
	public bool isFirstGuildProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isLegendarySundayActive")]
	public bool isLegendarySundayActiveProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(22, Name = "isQuestsNewAlert")]
	public bool isQuestsNewAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "isShowJoinedPopUp")]
	public bool isShowJoinedPopUpProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "isShowKickedPopUp")]
	public bool isShowKickedPopUpProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "joinGuildLevel")]
	public int joinGuildLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(23, Name = "levelRewards")]
	public Dictionary<Int32, Boolean> levelRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelGuilds() { }

	private override string BlackDeck.IDataModelGuilds.get_GuildId() { }

	private override int BlackDeck.IDataModelGuilds.get_GuildLevel() { }

	private override GuildRole BlackDeck.IDataModelGuilds.get_GuildRole() { }

	private override bool BlackDeck.IDataModelGuilds.get_IsLegendarySundayActive() { }

	private override bool BlackDeck.IDataModelGuilds.get_IsQuestsNewAlert() { }

	private override bool BlackDeck.IDataModelGuilds.get_IsShowJoinedPopUp() { }

	private override bool BlackDeck.IDataModelGuilds.get_IsShowKickedPopUp() { }

	private override int BlackDeck.IDataModelGuilds.get_JoinGuildLevel() { }

	private override IReadOnlyDictionary<Int32, Boolean> BlackDeck.IDataModelGuilds.get_LevelRewards() { }

	public string get_guildIdProto() { }

	public int get_guildLevelProto() { }

	public int get_guildRoleProto() { }

	public bool get_isFirstGuildProto() { }

	public bool get_isLegendarySundayActiveProto() { }

	public bool get_isQuestsNewAlertProto() { }

	public bool get_isShowJoinedPopUpProto() { }

	public bool get_isShowKickedPopUpProto() { }

	public int get_joinGuildLevelProto() { }

	public Dictionary<Int32, Boolean> get_levelRewardsProto() { }

	public void set_guildIdProto(string value) { }

	public void set_guildLevelProto(int value) { }

	public void set_guildRoleProto(int value) { }

	public void set_isFirstGuildProto(bool value) { }

	public void set_isLegendarySundayActiveProto(bool value) { }

	public void set_isQuestsNewAlertProto(bool value) { }

	public void set_isShowJoinedPopUpProto(bool value) { }

	public void set_isShowKickedPopUpProto(bool value) { }

	public void set_joinGuildLevelProto(int value) { }

	public void set_levelRewardsProto(Dictionary<Int32, Boolean> value) { }

}

