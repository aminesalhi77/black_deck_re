using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersCheatGuildWarDelete : NetworkParametersBase
{
	[JsonProperty("war_ids")]
	public List<string> warIds;
}
