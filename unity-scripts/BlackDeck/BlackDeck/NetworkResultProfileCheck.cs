using System;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultProfileCheck : NetworkBackendResult
{
	[JsonProperty("VolatileRevisionsUpdate")]
	public VolatileRevisionsUpdate VolatileRevisionsUpdate;

	[JsonProperty("GuildData")]
	public ProfileCheckGuildData ProfileCheckGuildData;

	[JsonProperty("Settings")]
	public NetworkPlayerSettings Settings;

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable { get; set; }
}
