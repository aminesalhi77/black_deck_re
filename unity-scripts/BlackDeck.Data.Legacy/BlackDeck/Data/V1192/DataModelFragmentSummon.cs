using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelFragmentSummon
{
	[JsonProperty("Shards")]
	public Dictionary<string, int> shards;

	[JsonProperty("Limit")]
	public Dictionary<string, int> limit;
}
