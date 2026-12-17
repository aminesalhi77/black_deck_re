using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWarLeaderboard : IEquatable<NetworkGuildWarLeaderboard>
{
	[JsonProperty("guild_info")]
	private NetworkGuildInfo guildInfo;

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo => null;

	public bool Equals(NetworkGuildWarLeaderboard other)
	{
		return false;
	}
}
