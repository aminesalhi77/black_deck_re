using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public abstract class DataModelOfferBase
{
	[JsonProperty("Id")]
	public string id { get; private set; }

	public DataModelOfferBase()
	{
	}

	public DataModelOfferBase(string id, List<DataModelItem> items)
	{
	}
}
