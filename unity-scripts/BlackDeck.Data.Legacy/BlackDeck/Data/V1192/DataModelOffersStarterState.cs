using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOffersStarterState
{
	[JsonProperty("starter")]
	public int starter { get; private set; }

	[JsonProperty("starter_alt")]
	public int starter_alt { get; private set; }

	[JsonProperty("add_small")]
	public int add_small { get; private set; }

	[JsonProperty("add_big")]
	public int add_big { get; private set; }

	[JsonProperty("mainCycle")]
	public int mainCycle { get; private set; }

	public DataModelOffersStarterState()
	{
	}

	public DataModelOffersStarterState(int starter, int starter_alt, int add_small, int add_big, int mainCycle)
	{
	}
}
