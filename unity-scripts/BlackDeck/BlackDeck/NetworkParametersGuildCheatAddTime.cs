using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildCheatAddTime : NetworkParametersBase
{
	[JsonProperty("Action")]
	public string Action;

	[JsonProperty("AddTimeMinutes")]
	public int AddTimeMinutes;
}
