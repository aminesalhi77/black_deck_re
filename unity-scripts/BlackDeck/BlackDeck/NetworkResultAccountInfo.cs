using System;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultAccountInfo : NetworkBackendResult
{
	[JsonProperty("AccountInfo")]
	public NetworkPlayer AccountInfo;
}
