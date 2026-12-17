using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersSendMessage : NetworkParametersBase
{
	[JsonProperty("Message")]
	public string Message;
}
