using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelProgressCampaign
{
	[JsonProperty("t")]
	public int Status;

	[JsonProperty("s")]
	public int Starts;

	[JsonProperty("w")]
	public List<int> Wins { get; set; }

	[JsonProperty("st")]
	public List<int> Stars { get; set; }
}
