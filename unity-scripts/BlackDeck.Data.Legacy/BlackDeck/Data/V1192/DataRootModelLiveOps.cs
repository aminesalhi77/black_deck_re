using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataRootModelLiveOps
{
	[JsonProperty("LiveOps")]
	public Dictionary<string, DataModelLiveOps> LiveOps { get; set; }

	[JsonConstructor]
	public DataRootModelLiveOps()
	{
	}
}
