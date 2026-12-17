namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildWarLeaderboard : IEquatable<NetworkGuildWarLeaderboard>
{
	[JsonProperty("guild_info")]
	private NetworkGuildInfo guildInfo; //Field offset: 0x10

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo
	{
		 get { } //Length: 8
	}

	public NetworkGuildWarLeaderboard() { }

	public override bool Equals(NetworkGuildWarLeaderboard other) { }

	public NetworkGuildInfo get_GuildInfo() { }

}

