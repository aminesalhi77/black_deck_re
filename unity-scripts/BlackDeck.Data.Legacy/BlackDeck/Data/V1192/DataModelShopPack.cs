using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelShopPack
{
	[JsonProperty("i")]
	public string Id { get; set; }

	[JsonProperty("u")]
	public long UpdateTime { get; set; }

	[JsonProperty("c")]
	public int CountBuys { get; set; }

	[JsonProperty("a")]
	public bool IsShowAlert { get; set; }

	[JsonConstructor]
	public DataModelShopPack()
	{
	}

	public DataModelShopPack(string id)
	{
	}
}
