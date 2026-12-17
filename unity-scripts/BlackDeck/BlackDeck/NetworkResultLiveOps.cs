using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultLiveOps : NetworkBackendResult
{
	[JsonProperty("LiveOps")]
	public Dictionary<string, List<LiveOpsEntity>> LiveOps;

	[JsonProperty("LiveOpsGroups")]
	public Dictionary<string, int> LiveOpsGroups;
}
