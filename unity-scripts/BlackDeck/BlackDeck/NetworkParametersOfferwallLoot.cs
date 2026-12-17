using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersOfferwallLoot : NetworkParametersBase
{
	[JsonProperty("offerwall_ids")]
	public List<string> OfferwallIds;
}
