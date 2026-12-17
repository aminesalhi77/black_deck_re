using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkResultDecksGet : NetworkBackendResult
{
	[JsonProperty("decks")]
	public IReadOnlyList<NetworkPlayerDeck> decks;
}
