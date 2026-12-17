using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildUserDemote : NetworkParametersUser
{
	[JsonProperty("BanDuration")]
	public long BanDuration;

	[JsonProperty("ClearMessages")]
	public bool ClearMessages;
}
