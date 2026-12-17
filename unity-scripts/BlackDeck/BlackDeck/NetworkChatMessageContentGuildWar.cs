using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildWar
{
	[JsonProperty("wars")]
	private List<NetworkGuildWarInfo> wars;

	[JsonProperty("guilds_info")]
	private List<NetworkGuildInfo> guilds;

	[JsonProperty("is_remove")]
	private bool isRemove;

	[JsonProperty("is_remove_guilds_info")]
	private bool isRemoveGuildsInfo;

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarInfo> Wars => null;

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildInfo> Guilds => null;

	[JsonIgnore]
	public bool IsRemove => false;

	[JsonIgnore]
	public bool IsRemoveGuildsInfo => false;
}
