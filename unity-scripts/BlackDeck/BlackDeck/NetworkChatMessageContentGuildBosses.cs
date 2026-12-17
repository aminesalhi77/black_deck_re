using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildBosses
{
	[JsonProperty("bosses")]
	private NetworkGuildBosses guildBosses;

	[JsonIgnore]
	public NetworkGuildBosses GuildBosses => null;
}
