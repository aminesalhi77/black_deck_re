using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBosses
{
	[JsonProperty("BossesInfo")]
	private List<NetworkGuildBossInfo> bossesInfo;

	[JsonIgnore]
	public List<NetworkGuildBossInfo> BossesInfo => null;
}
