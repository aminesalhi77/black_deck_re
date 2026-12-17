using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultArenaRefresh : NetworkBackendResult
{
	[JsonProperty("Leaders")]
	public List<IDataModelArenaPlayer> Leaders;

	[JsonProperty("Enemies")]
	public List<IDataModelArenaPlayer> Enemies;

	[JsonProperty("Position")]
	public int Position;

	[JsonProperty("GuildsShortInfo")]
	public Dictionary<string, NetworkGuildInfo> GuildsShortInfo;
}
