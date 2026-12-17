using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

public class NetworkResultGuildWarBattleEmptyResult : NetworkBackendResult
{
	[JsonProperty("actions")]
	public List<NetworkGuildWarAction> Actions;
}
