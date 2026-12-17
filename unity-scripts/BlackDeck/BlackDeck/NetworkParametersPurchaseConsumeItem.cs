using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersPurchaseConsumeItem : NetworkParametersBase
{
	[JsonProperty("ItemId")]
	public string itemId;
}
