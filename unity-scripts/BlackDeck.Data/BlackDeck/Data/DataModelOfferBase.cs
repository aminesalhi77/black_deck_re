using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

[Serializable]
public abstract class DataModelOfferBase : DataModelBase, IDataOfferBase
{
	private IOfferConfig? _config;

	[JsonProperty("Id")]
	public string id { get; internal set; }

	[JsonIgnore]
	string IDataOfferBase.Id => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelItem> Items { get; internal set; }

	protected DataModelOfferBase()
	{
	}

	protected DataModelOfferBase(string id, List<DataModelItem>? items)
	{
	}

	public void SetItems(List<DataModelItem>? newItems)
	{
	}

	public IOfferConfig GetConfig()
	{
		return null;
	}
}
