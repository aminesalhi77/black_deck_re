using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildActions
{
	[JsonProperty("actions")]
	private List<NetworkGuildWarAction> actions;

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarAction> Actions => null;
}
