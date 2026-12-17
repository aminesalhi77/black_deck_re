using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildChampions
{
	[JsonProperty("champions")]
	private List<NetworkGuildWarChampion> champions;

	[JsonProperty("is_remove")]
	private bool isRemove;

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarChampion> Champions => null;

	[JsonIgnore]
	public bool IsRemove => false;
}
