using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersGuildWarChampionsUpdate : NetworkParametersBase
{
	[JsonProperty("users_ids")]
	public List<string> UserIds;

	[JsonProperty("auto_champions")]
	public bool AutoChampions;
}
