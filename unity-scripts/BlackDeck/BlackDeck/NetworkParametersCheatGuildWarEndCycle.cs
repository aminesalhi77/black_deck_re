using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersCheatGuildWarEndCycle : NetworkParametersBase
{
	[JsonProperty("week")]
	public int week;

	[JsonProperty("guild_shard")]
	public string guildShard;

	[JsonProperty("guilds_count")]
	public int guildsCount;

	[JsonProperty("is_up")]
	public bool isUp;

	[JsonProperty("is_move_only_my_guild")]
	public bool isMoveOnlyMyGuild;
}
