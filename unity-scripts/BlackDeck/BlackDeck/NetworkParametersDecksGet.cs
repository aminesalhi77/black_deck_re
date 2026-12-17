using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersDecksGet : NetworkParametersBase
{
	[JsonProperty("decks")]
	public IReadOnlyList<string> decks;
}
