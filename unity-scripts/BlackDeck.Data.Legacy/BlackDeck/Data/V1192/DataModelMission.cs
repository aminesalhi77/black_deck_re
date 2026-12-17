using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelMission
{
	[JsonProperty("i")]
	public int Index { get; private set; }

	[JsonProperty("c")]
	public bool Collected { get; private set; }

	[JsonProperty("v")]
	public int ValueCurrent { get; private set; }

	public DataModelMission(int index, bool collected, int value)
	{
	}
}
