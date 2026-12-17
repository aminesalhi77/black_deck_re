using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultArenaInfo : NetworkBackendResult
{
	[JsonProperty("Enemies")]
	public List<IDataModelArenaPlayer> Enemies;

	[JsonProperty("EnemiesExcludeDefend")]
	public bool[] EnemiesExcludeDefend;

	[JsonProperty("GuildsInfo")]
	public Dictionary<string, NetworkGuildInfo> GuildsInfo;

	[JsonProperty("decks")]
	public IReadOnlyList<NetworkPlayerDeck> decks;
}
