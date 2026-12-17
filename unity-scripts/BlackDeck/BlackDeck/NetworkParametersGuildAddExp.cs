using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildAddExp : NetworkParametersBase
{
	[JsonProperty("AddExp")]
	public int AddExp;

	[JsonProperty("MaxExp")]
	public int MaxExp;
}
