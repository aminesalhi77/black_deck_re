using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersGuildRequestAutoJoin : NetworkParametersBase
{
	[JsonProperty("LangTag")]
	public string LangTag;
}
