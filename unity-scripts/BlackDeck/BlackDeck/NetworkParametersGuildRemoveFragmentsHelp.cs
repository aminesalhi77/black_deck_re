using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildRemoveFragmentsHelp : NetworkParametersBase
{
	[JsonProperty("MessageId")]
	public string MessageId;
}
