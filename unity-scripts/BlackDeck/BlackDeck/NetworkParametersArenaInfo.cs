using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersArenaInfo : NetworkParametersBase
{
	[JsonProperty("PlayersIds")]
	public IReadOnlyList<string> PlayersIds;

	[JsonProperty("PlayersExcludeAttack")]
	public IReadOnlyList<bool> PlayersExcludeAttack;

	[JsonProperty("PlayersExcludeDefend")]
	public IReadOnlyList<bool> PlayersExcludeDefend;

	[JsonProperty("IsGuildInfo")]
	public bool IsGuildInfo;

	[JsonProperty("decks")]
	public List<string> Decks;
}
