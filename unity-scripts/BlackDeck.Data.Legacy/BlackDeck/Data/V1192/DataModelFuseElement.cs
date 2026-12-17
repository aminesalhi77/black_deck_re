using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelFuseElement
{
	[JsonProperty("cards")]
	public Dictionary<string, string> Slots;
}
