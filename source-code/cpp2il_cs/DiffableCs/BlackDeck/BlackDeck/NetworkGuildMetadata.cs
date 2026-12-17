namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildMetadata
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public int week; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <GetGuildLeagueByWeek>b__0(NetworkGuildWarMetadataLeaderboard l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public NetworkGuildWarMetadataLeaderboard leaderboard; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <UpdateMetadata>b__0(NetworkGuildWarMetadataLeaderboard l) { }

	}

	[JsonProperty("MinRank")]
	private int minRank; //Field offset: 0x10
	[JsonProperty("AnnouncementMessage")]
	private NetworkGuildAnnouncementMessage announcementMessage; //Field offset: 0x18
	[JsonProperty("Bosses")]
	private NetworkGuildMetadataBosses bosses; //Field offset: 0x20
	[JsonProperty("Level")]
	private NetworkGuildLevel level; //Field offset: 0x28
	[JsonProperty("GuildWarLeaderboards")]
	private List<NetworkGuildWarMetadataLeaderboard> guildWardLeaderboards; //Field offset: 0x30
	[JsonProperty("GuildShard")]
	private string guildShard; //Field offset: 0x38
	[JsonProperty("AutoChampions")]
	private bool autoChampions; //Field offset: 0x40
	[JsonProperty("GuildWarVersion")]
	private string version; //Field offset: 0x48
	[JsonProperty("GuildLeague")]
	private GuildWarLeague guildLeague; //Field offset: 0x50

	[JsonIgnore]
	public NetworkGuildAnnouncementMessage AnnouncementMessage
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool AutoChampions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildMetadataBosses Bosses
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildWarLeague GuildLeague
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string GuildShard
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkGuildLevel Level
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int MinRank
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Version
	{
		 get { } //Length: 8
	}

	public NetworkGuildMetadata() { }

	public virtual bool Equals(object obj) { }

	public NetworkGuildAnnouncementMessage get_AnnouncementMessage() { }

	public bool get_AutoChampions() { }

	public NetworkGuildMetadataBosses get_Bosses() { }

	public GuildWarLeague get_GuildLeague() { }

	public string get_GuildShard() { }

	public NetworkGuildLevel get_Level() { }

	public int get_MinRank() { }

	public string get_Version() { }

	public NetworkGuildWarMetadataLeaderboard GetCurrentGuildLeague() { }

	public NetworkGuildWarMetadataLeaderboard GetGuildLeagueByWeek(int week) { }

	[NullableContext(2)]
	public NetworkGuildWarMetadataLeaderboard GetPreviousGuildLeague() { }

	public void UpdateMetadata(NetworkGuildMetadata otherMetadata, GuildChangeStatsType statsType, string source) { }

}

