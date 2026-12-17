using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildMetadata
{
	[JsonProperty("MinRank")]
	private int minRank;

	[JsonProperty("AnnouncementMessage")]
	private NetworkGuildAnnouncementMessage announcementMessage;

	[JsonProperty("Bosses")]
	private NetworkGuildMetadataBosses bosses;

	[JsonProperty("Level")]
	private NetworkGuildLevel level;

	[JsonProperty("GuildWarLeaderboards")]
	private List<NetworkGuildWarMetadataLeaderboard> guildWardLeaderboards;

	[JsonProperty("GuildShard")]
	private string guildShard;

	[JsonProperty("AutoChampions")]
	private bool autoChampions;

	[JsonProperty("GuildWarVersion")]
	private string version;

	[JsonProperty("GuildLeague")]
	private ConfigEnums.GuildWarLeague guildLeague;

	[JsonIgnore]
	public int MinRank => 0;

	[JsonIgnore]
	public NetworkGuildAnnouncementMessage AnnouncementMessage => null;

	[JsonIgnore]
	public NetworkGuildMetadataBosses Bosses => null;

	[JsonIgnore]
	public NetworkGuildLevel Level => null;

	[JsonIgnore]
	public string GuildShard => null;

	[JsonIgnore]
	public bool AutoChampions => false;

	[JsonIgnore]
	public string Version => null;

	[JsonIgnore]
	public ConfigEnums.GuildWarLeague GuildLeague => ConfigEnums.GuildWarLeague.None;

	public NetworkGuildWarMetadataLeaderboard GetCurrentGuildLeague()
	{
		return null;
	}

	public NetworkGuildWarMetadataLeaderboard? GetPreviousGuildLeague()
	{
		return null;
	}

	public NetworkGuildWarMetadataLeaderboard GetGuildLeagueByWeek(int week)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public void UpdateMetadata(NetworkGuildMetadata otherMetadata, GuildChangeStatsType statsType, string source)
	{
	}
}
