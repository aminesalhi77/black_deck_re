using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataModelFuse
{
	[JsonProperty("ShowedAlerts")]
	public List<string> idShowedAlerts;

	[JsonProperty("FuseLimit")]
	public Dictionary<string, int> FuseLimit;

	[JsonProperty("Fuses")]
	public Dictionary<string, DataModelFuseElement> Fuses;
}
