using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersInventoryGet : NetworkParametersBase
{
	[JsonProperty("IsAll")]
	public bool IsAll;
}
