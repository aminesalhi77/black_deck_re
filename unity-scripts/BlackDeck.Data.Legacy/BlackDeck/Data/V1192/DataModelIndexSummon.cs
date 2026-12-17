using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelIndexSummon
{
	[JsonProperty("SummonType")]
	public string summonType;

	[JsonProperty("Indexes")]
	public List<int> indexes;

	[JsonConstructor]
	public DataModelIndexSummon()
	{
	}

	public DataModelIndexSummon(string newSummonType, int[] newIndexes)
	{
	}
}
