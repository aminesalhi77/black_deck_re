using System;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultCdnConfig : NetworkBackendResult
{
	[JsonProperty("configs")]
	public NetworkConfigInfo[] Configs { get; private set; }
}
