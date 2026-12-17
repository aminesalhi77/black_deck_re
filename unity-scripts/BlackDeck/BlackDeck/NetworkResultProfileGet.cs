using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackDeck;

[Serializable]
public class NetworkResultProfileGet : NetworkBackendResult
{
	[JsonProperty("UniqueIds")]
	public List<string>? UniqueIds { get; set; }

	[JsonProperty("Settings")]
	public NetworkPlayerSettings? Settings { get; set; }

	[JsonProperty("MailConfig")]
	public JValue? MailConfig { get; set; }

	[JsonProperty("Data")]
	public Dictionary<string, string>? Data { get; set; }

	[JsonProperty("GuildData")]
	public NetworkGuildData? GuildData { get; set; }

	[JsonProperty("decks")]
	public IReadOnlyList<NetworkPlayerDeck>? decks { get; set; }

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable { get; set; }
}
