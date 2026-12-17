using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelSparringPitSlot
{
	[JsonProperty("level")]
	public int level { get; set; }

	[JsonProperty("cardId")]
	public string cardId { get; set; }

	[JsonProperty("timer")]
	public long timer { get; set; }

	[JsonConstructor]
	public DataModelSparringPitSlot()
	{
	}
}
