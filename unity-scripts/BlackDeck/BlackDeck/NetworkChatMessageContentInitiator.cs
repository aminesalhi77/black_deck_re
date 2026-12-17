using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentInitiator
{
	[JsonProperty("initiator_id")]
	private string initiatorId;

	[JsonProperty("initiator_username")]
	private string initiatorUsername;

	[JsonIgnore]
	public string InitiatorId => null;

	[JsonIgnore]
	public string InitiatorUsername => null;
}
