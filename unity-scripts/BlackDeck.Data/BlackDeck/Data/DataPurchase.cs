using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataPurchase : IDataPurchase, IShopItemConfig
{
	[JsonProperty("t")]
	[ProtoMember(1)]
	public long time;

	[JsonProperty("i")]
	[ProtoMember(7)]
	public string shopItemId;

	[ProtoMember(2)]
	[JsonProperty("p")]
	public string productId;

	[JsonProperty("o")]
	[ProtoMember(3)]
	public string? offerId;

	[ProtoMember(4)]
	[JsonProperty("l")]
	public List<DataModelItem> loot;

	[ProtoMember(5)]
	[JsonProperty("c")]
	public bool isConsumed;

	[ProtoMember(6)]
	[JsonProperty("pl")]
	public string? placementId;

	[JsonIgnore]
	public long Time => 0L;

	[JsonIgnore]
	public string Id => null;

	[JsonIgnore]
	public string ProductId => null;

	[JsonIgnore]
	public string? OfferId => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelItem> Loot => null;

	[JsonIgnore]
	public bool IsConsumed => false;

	[JsonIgnore]
	public string? PlacementId => null;
}
