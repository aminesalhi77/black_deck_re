using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildInfo
{
	[JsonProperty("guild_info")]
	private NetworkGuildInfo guildInfo;

	[JsonProperty("type")]
	private int type;

	[JsonProperty("source")]
	private string source;

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo => null;

	[JsonIgnore]
	public int Type => 0;

	[JsonIgnore]
	public string Source => null;
}
