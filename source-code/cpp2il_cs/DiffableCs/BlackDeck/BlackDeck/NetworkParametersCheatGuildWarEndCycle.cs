namespace BlackDeck;

public class NetworkParametersCheatGuildWarEndCycle : NetworkParametersBase
{
	[JsonProperty("week")]
	public int week; //Field offset: 0x88
	[JsonProperty("guild_shard")]
	[Nullable(1)]
	public string guildShard; //Field offset: 0x90
	[JsonProperty("guilds_count")]
	public int guildsCount; //Field offset: 0x98
	[JsonProperty("is_up")]
	public bool isUp; //Field offset: 0x9C
	[JsonProperty("is_move_only_my_guild")]
	public bool isMoveOnlyMyGuild; //Field offset: 0x9D

	public NetworkParametersCheatGuildWarEndCycle() { }

}

