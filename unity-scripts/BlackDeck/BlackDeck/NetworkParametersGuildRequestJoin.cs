using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildRequestJoin : NetworkParametersBase
{
	[JsonProperty("GuildId")]
	public string GuildId;

	[JsonProperty("RequestMessage")]
	public string RequestMessage;
}
