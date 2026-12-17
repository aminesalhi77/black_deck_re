namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataPurchase : IDataPurchase, IShopItemConfig
{
	[JsonProperty("t")]
	[ProtoMember(1)]
	public long time; //Field offset: 0x10
	[JsonProperty("i")]
	[ProtoMember(7)]
	public string shopItemId; //Field offset: 0x18
	[JsonProperty("p")]
	[ProtoMember(2)]
	public string productId; //Field offset: 0x20
	[JsonProperty("o")]
	[Nullable(2)]
	[ProtoMember(3)]
	public string offerId; //Field offset: 0x28
	[JsonProperty("l")]
	[ProtoMember(4)]
	public List<DataModelItem> loot; //Field offset: 0x30
	[JsonProperty("c")]
	[ProtoMember(5)]
	public bool isConsumed; //Field offset: 0x38
	[JsonProperty("pl")]
	[Nullable(2)]
	[ProtoMember(6)]
	public string placementId; //Field offset: 0x40

	[JsonIgnore]
	public override string Id
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsConsumed
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelItem> Loot
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public override string OfferId
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public override string PlacementId
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string ProductId
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override long Time
	{
		 get { } //Length: 8
	}

	public DataPurchase() { }

	public override string get_Id() { }

	public override bool get_IsConsumed() { }

	public override IReadOnlyList<IDataModelItem> get_Loot() { }

	[NullableContext(2)]
	public override string get_OfferId() { }

	[NullableContext(2)]
	public override string get_PlacementId() { }

	public override string get_ProductId() { }

	public override long get_Time() { }

}

