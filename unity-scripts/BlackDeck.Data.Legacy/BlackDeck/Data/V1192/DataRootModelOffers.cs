using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelOffers
{
	[JsonProperty("Segments")]
	public List<string> Segments { get; private set; }

	[JsonProperty("OffersState")]
	public DataModelOffersState OffersState { get; private set; }

	[JsonProperty("MultiSelectAttackTypeIndex")]
	public int MultiSelectAttackTypeIndex { get; private set; }

	[JsonProperty("MultiSelectFactionIndex")]
	public int MultiSelectFactionIndex { get; private set; }

	public DataRootModelOffers()
	{
	}

	public DataRootModelOffers(IEnumerable<string> segments, DataModelOffersState offersState, int multiSelectFactionIndex, int multiSelectAttackTypeIndex)
	{
	}
}
