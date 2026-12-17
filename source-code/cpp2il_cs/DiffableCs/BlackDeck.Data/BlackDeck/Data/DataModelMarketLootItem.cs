namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelMarketLootItem : DataModelBase, IDataModelMarketLootItem
{
	[JsonProperty("Item")]
	public DataModelItem Item; //Field offset: 0x10
	[JsonProperty("Id")]
	public string Id; //Field offset: 0x18
	[JsonProperty("Price")]
	public int Price; //Field offset: 0x20
	[JsonProperty("IsPurchase")]
	public ObscuredBool IsPurchase; //Field offset: 0x24

	[JsonIgnore]
	private override string BlackDeck.IDataModelMarketLootItem.Id
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelMarketLootItem.IsPurchase
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override IDataModelItem BlackDeck.IDataModelMarketLootItem.Item
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelMarketLootItem.Price
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Id")]
	public string IdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsPurchase")]
	public bool IsPurchaseProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Item")]
	public DataModelItem ItemProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Price")]
	public int PriceProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelMarketLootItem() { }

	public DataModelMarketLootItem(string id, int price) { }

	private override string BlackDeck.IDataModelMarketLootItem.get_Id() { }

	private override bool BlackDeck.IDataModelMarketLootItem.get_IsPurchase() { }

	private override IDataModelItem BlackDeck.IDataModelMarketLootItem.get_Item() { }

	private override int BlackDeck.IDataModelMarketLootItem.get_Price() { }

	public string get_IdProto() { }

	public bool get_IsPurchaseProto() { }

	public DataModelItem get_ItemProto() { }

	public int get_PriceProto() { }

	public void set_IdProto(string value) { }

	public void set_IsPurchaseProto(bool value) { }

	public void set_ItemProto(DataModelItem value) { }

	public void set_PriceProto(int value) { }

}

