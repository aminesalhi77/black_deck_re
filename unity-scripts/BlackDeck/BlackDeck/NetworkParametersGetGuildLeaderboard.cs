using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersGetGuildLeaderboard : NetworkParametersBase
{
	[JsonProperty("week")]
	public int Week;

	[JsonProperty("guild_shard")]
	public string GuildShard;
}
