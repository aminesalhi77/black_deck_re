using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersGuildWarBattleEmpty : NetworkParametersBase
{
	[JsonProperty("war_id")]
	public string WarId;

	[JsonProperty("actions")]
	public List<NetworkGuildWarAction> Actions;
}
