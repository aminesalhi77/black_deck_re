using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultGetGuildLeaderboard : NetworkBackendResult
{
	[JsonProperty("leaderboard")]
	public List<NetworkGuildWarLeaderboard> Leaderboard;
}
