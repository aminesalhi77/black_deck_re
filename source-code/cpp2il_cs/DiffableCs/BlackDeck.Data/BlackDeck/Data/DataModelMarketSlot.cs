namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelMarketSlot : DataModelBase, IDataModelMarketSlot
{
	[JsonProperty("IsLock")]
	public ObscuredBool IsLock; //Field offset: 0x10
	[JsonProperty("LootItem")]
	public DataModelMarketLootItem LootItem; //Field offset: 0x20

	private override bool BlackDeck.IDataModelMarketSlot.IsLock
	{
		private get { } //Length: 20
	}

	private override IDataModelMarketLootItem BlackDeck.IDataModelMarketSlot.Item
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "IsLock")]
	public bool IsLockProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "LootItem")]
	public DataModelMarketLootItem LootItemProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelMarketSlot() { }

	public DataModelMarketSlot(bool isLock, DataModelMarketLootItem item) { }

	private override bool BlackDeck.IDataModelMarketSlot.get_IsLock() { }

	private override IDataModelMarketLootItem BlackDeck.IDataModelMarketSlot.get_Item() { }

	public bool get_IsLockProto() { }

	public DataModelMarketLootItem get_LootItemProto() { }

	public void set_IsLockProto(bool value) { }

	public void set_LootItemProto(DataModelMarketLootItem value) { }

}

