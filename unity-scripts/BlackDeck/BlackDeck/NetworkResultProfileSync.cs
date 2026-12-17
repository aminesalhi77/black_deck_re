using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultProfileSync : NetworkBackendResult
{
	[JsonProperty("UniqueIds")]
	public List<string> UniqueIds;

	[JsonProperty("AntiCheatState")]
	public int AntiCheatState;

	[JsonProperty("AntiCheatReason")]
	public string AntiCheatReason;

	[JsonProperty("AntiCheatError")]
	public string AntiCheatError;

	[JsonProperty("Settings")]
	public NetworkPlayerSettings Settings;

	public NetworkGuildInfo GuildInfo;

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable { get; set; }
}
