using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersFragmentsHelp : NetworkParametersBase
{
	[JsonProperty("MaxFragmentsCount")]
	public int MaxFragmentsCount;

	[JsonProperty("CardId")]
	public string CardId;

	[JsonProperty("CurrentMessageId")]
	public string CurrentMessageId;

	[JsonProperty("RequestDuration")]
	public int RequestDuration;
}
