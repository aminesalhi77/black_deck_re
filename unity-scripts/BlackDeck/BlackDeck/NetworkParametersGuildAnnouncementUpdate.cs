using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildAnnouncementUpdate : NetworkParametersBase
{
	[JsonProperty("Message")]
	public string Message;
}
