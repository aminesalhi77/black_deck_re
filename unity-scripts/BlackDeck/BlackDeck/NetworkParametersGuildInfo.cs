using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildInfo : NetworkParametersBase
{
	[JsonProperty("GuildId")]
	public string GuildId;

	[JsonProperty("BossesRevision")]
	public List<NetworkGuildBossRevision> BossesRevision;

	[JsonProperty("DisableSendWars")]
	public bool DisableSendWars;
}
