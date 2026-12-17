using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersDecksSync : NetworkParametersBase
{
	[JsonProperty("decks")]
	public IReadOnlyList<NetworkPlayerDeck> decks;
}
