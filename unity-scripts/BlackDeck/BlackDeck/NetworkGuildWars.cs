using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWars
{
	[JsonProperty("wars")]
	private List<NetworkGuildWarInfo> wars;

	[JsonProperty("actions")]
	private List<NetworkGuildWarAction> actions;

	[JsonProperty("champions")]
	private List<NetworkGuildWarChampion> champions;

	[JsonProperty("guilds_info")]
	private List<NetworkGuildInfo> guildsInfo;

	[JsonIgnore]
	public List<NetworkGuildWarInfo> Wars => null;

	[JsonIgnore]
	public List<NetworkGuildWarAction> Actions => null;

	[JsonIgnore]
	public List<NetworkGuildWarChampion> Champions => null;

	[JsonIgnore]
	public List<NetworkGuildInfo> GuildsInfo => null;
}
