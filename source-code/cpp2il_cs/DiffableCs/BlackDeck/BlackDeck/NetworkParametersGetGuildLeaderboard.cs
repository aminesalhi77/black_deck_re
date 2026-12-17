namespace BlackDeck;

public sealed class NetworkParametersGetGuildLeaderboard : NetworkParametersBase
{
	[JsonProperty("week")]
	public int Week; //Field offset: 0x88
	[JsonProperty("guild_shard")]
	[Nullable(1)]
	public string GuildShard; //Field offset: 0x90

	public NetworkParametersGetGuildLeaderboard() { }

}

