using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOfferInactive : DataModelOfferBase
{
	[JsonProperty("DaysInactive")]
	public int daysInactive { get; private set; }

	[JsonConstructor]
	private DataModelOfferInactive()
	{
	}

	public DataModelOfferInactive(string id, List<DataModelItem> item, int dayInactive)
	{
	}
}
