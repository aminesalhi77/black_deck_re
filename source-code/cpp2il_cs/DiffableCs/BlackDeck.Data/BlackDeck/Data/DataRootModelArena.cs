namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelArena : DataRootModelBase, IDataModelArena
{
	[JsonProperty("Cups")]
	internal ObscuredInt cups; //Field offset: 0x10
	[JsonProperty("League")]
	internal Leagues league; //Field offset: 0x24
	[JsonProperty("Position")]
	internal ObscuredInt position; //Field offset: 0x28
	[JsonProperty("IsLeaguesChanged")]
	internal ObscuredBool isLeaguesChanged; //Field offset: 0x3C
	[JsonProperty("RankingLeague")]
	internal ObscuredInt rankingLeague; //Field offset: 0x48
	[JsonProperty("ActiveEnemy")]
	internal DataModelArenaPlayer activeEnemy; //Field offset: 0x60
	[JsonProperty("StartsCount")]
	internal ObscuredInt startsCount; //Field offset: 0x68
	[JsonProperty("WinHistory")]
	internal List<String> winHistory; //Field offset: 0x80
	[JsonProperty("UnclaimedRewards")]
	internal List<Leagues> unclaimedRewards; //Field offset: 0x88
	[JsonProperty("CrystalLeagueRewardPosition")]
	internal ObscuredInt crystalLeagueRewardPosition; //Field offset: 0x90
	[JsonProperty("LastBattleTimestamp")]
	internal ObscuredLong lastBattleTimestamp; //Field offset: 0xA8
	[JsonProperty("ListId")]
	internal ObscuredString listId; //Field offset: 0xD0
	[JsonProperty("LeagueSeasonChestId")]
	internal ObscuredString leagueSeasonChestId; //Field offset: 0xD8
	[JsonProperty("cml")]
	internal Dictionary<Int32, ObscuredInt> completedMissionsLeagues; //Field offset: 0xE0
	[JsonProperty("umr")]
	internal Dictionary<Int32, ObscuredInt> unclaimedMissionsRewards; //Field offset: 0xE8
	[JsonProperty("Version")]
	internal ObscuredString version; //Field offset: 0xF0
	[JsonIgnore]
	internal List<DataModelArenaPlayer> Leaderboard; //Field offset: 0xF8
	[JsonIgnore]
	internal Dictionary<String, NetworkGuildInfo> GuildsInfo; //Field offset: 0x100
	[Nullable(2)]
	private DataModelArenaPlayer _oldActiveEnemy; //Field offset: 0x108

	[JsonIgnore]
	[ProtoMember(6, Name = "activeEnemy")]
	public DataModelArenaPlayer activeEnemyProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override IDataModelArenaPlayer BlackDeck.IDataModelArena.ActiveEnemy
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<Int32, Leagues> BlackDeck.IDataModelArena.CompletedMissionsLeagues
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelArena.CrystalLeagueRewardPosition
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelArena.Cups
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override Dictionary<String, NetworkGuildInfo> BlackDeck.IDataModelArena.GuildsShortInfo
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelArena.IsLeaguesChanged
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelArena.LastBattleTimestamp
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelArenaPlayer> BlackDeck.IDataModelArena.Leaderboard
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override Leagues BlackDeck.IDataModelArena.League
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelArena.LeagueSeasonChestId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelArena.ListId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelArena.Position
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelArena.RankingLeague
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelArena.StartsCount
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<Int32, Leagues> BlackDeck.IDataModelArena.UnclaimedMissionsRewards
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyList<Leagues> BlackDeck.IDataModelArena.UnclaimedRewards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelArena.WinHistory
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "completedMissionsLeagues")]
	public IDictionary<Int32, Int32> completedMissionsLeaguesProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "crystalLeagueRewardPosition")]
	public int crystalLeagueRewardPositionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "cups")]
	public int cupsProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "isLeaguesChanged")]
	public bool isLeaguesChangedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "lastBattleTimestamp")]
	public long lastBattleTimestampProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "league")]
	public int leagueProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "leagueSeasonChestId")]
	public string leagueSeasonChestIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "listId")]
	public string listIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "position")]
	public int positionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "rankingLeague")]
	public int rankingLeagueProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "startsCount")]
	public int startsCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "unclaimedMissionsRewards")]
	public IDictionary<Int32, Int32> unclaimedMissionsRewardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "unclaimedRewards")]
	public IList<Int32> unclaimedRewardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(16, Name = "version")]
	public string versionProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "winHistory")]
	public List<String> winHistoryProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelArena() { }

	private override IDataModelArenaPlayer BlackDeck.IDataModelArena.get_ActiveEnemy() { }

	private override IReadOnlyDictionary<Int32, Leagues> BlackDeck.IDataModelArena.get_CompletedMissionsLeagues() { }

	private override int BlackDeck.IDataModelArena.get_CrystalLeagueRewardPosition() { }

	private override int BlackDeck.IDataModelArena.get_Cups() { }

	private override Dictionary<String, NetworkGuildInfo> BlackDeck.IDataModelArena.get_GuildsShortInfo() { }

	private override bool BlackDeck.IDataModelArena.get_IsLeaguesChanged() { }

	private override long BlackDeck.IDataModelArena.get_LastBattleTimestamp() { }

	private override IReadOnlyList<IDataModelArenaPlayer> BlackDeck.IDataModelArena.get_Leaderboard() { }

	private override Leagues BlackDeck.IDataModelArena.get_League() { }

	private override string BlackDeck.IDataModelArena.get_LeagueSeasonChestId() { }

	private override string BlackDeck.IDataModelArena.get_ListId() { }

	private override int BlackDeck.IDataModelArena.get_Position() { }

	private override int BlackDeck.IDataModelArena.get_RankingLeague() { }

	private override int BlackDeck.IDataModelArena.get_StartsCount() { }

	private override IReadOnlyDictionary<Int32, Leagues> BlackDeck.IDataModelArena.get_UnclaimedMissionsRewards() { }

	private override IReadOnlyList<Leagues> BlackDeck.IDataModelArena.get_UnclaimedRewards() { }

	private override IReadOnlyList<String> BlackDeck.IDataModelArena.get_WinHistory() { }

	public DataModelArenaPlayer get_activeEnemyProto() { }

	public IDictionary<Int32, Int32> get_completedMissionsLeaguesProto() { }

	public int get_crystalLeagueRewardPositionProto() { }

	public int get_cupsProto() { }

	public bool get_isLeaguesChangedProto() { }

	public long get_lastBattleTimestampProto() { }

	public int get_leagueProto() { }

	public string get_leagueSeasonChestIdProto() { }

	public string get_listIdProto() { }

	public int get_positionProto() { }

	public int get_rankingLeagueProto() { }

	public int get_startsCountProto() { }

	public IDictionary<Int32, Int32> get_unclaimedMissionsRewardsProto() { }

	public IList<Int32> get_unclaimedRewardsProto() { }

	public string get_versionProto() { }

	public List<String> get_winHistoryProto() { }

	public override bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards) { }

	public void set_activeEnemyProto(DataModelArenaPlayer value) { }

	public void set_completedMissionsLeaguesProto(IDictionary<Int32, Int32> value) { }

	public void set_crystalLeagueRewardPositionProto(int value) { }

	public void set_cupsProto(int value) { }

	public void set_isLeaguesChangedProto(bool value) { }

	public void set_lastBattleTimestampProto(long value) { }

	public void set_leagueProto(int value) { }

	public void set_leagueSeasonChestIdProto(string value) { }

	public void set_listIdProto(string value) { }

	public void set_positionProto(int value) { }

	public void set_rankingLeagueProto(int value) { }

	public void set_startsCountProto(int value) { }

	public void set_unclaimedMissionsRewardsProto(IDictionary<Int32, Int32> value) { }

	public void set_unclaimedRewardsProto(IList<Int32> value) { }

	public void set_versionProto(string value) { }

	public void set_winHistoryProto(List<String> value) { }

	public void UpdateActiveEnemy(DataModelArenaPlayer newActiveEnemy) { }

}

