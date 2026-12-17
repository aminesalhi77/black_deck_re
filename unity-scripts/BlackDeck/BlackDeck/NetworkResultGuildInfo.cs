using System;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildInfo : NetworkBackendResult
{
	[JsonProperty("GuildInfo")]
	public NetworkGuildInfo GuildInfo;

	[JsonProperty("GuildBosses")]
	public NetworkGuildBosses GuildBosses;

	[JsonProperty("guild_wars")]
	public NetworkGuildWars GuildWars;
}
