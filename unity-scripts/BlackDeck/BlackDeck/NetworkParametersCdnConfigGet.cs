using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersCdnConfigGet : NetworkParametersBase
{
	[JsonProperty("tags")]
	public string[] tags;
}
