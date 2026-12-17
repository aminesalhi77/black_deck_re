using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildUserAcceptReject : NetworkParametersUser
{
	[JsonProperty("MessageId")]
	public string MessageId;

	[JsonProperty("BanDuration")]
	public long BanDuration;
}
