namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultGuildInfo : NetworkBackendResult
{
	[JsonProperty("GuildInfo")]
	public NetworkGuildInfo GuildInfo; //Field offset: 0x48
	[JsonProperty("GuildBosses")]
	public NetworkGuildBosses GuildBosses; //Field offset: 0x50
	[JsonProperty("guild_wars")]
	public NetworkGuildWars GuildWars; //Field offset: 0x58

	public NetworkResultGuildInfo() { }

}

