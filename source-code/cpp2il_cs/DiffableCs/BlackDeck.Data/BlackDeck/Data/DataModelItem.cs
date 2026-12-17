namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelItem : DataModelBase, IDataModelItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, DataModelItem> <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelItem, Boolean> <>9__33_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DataModelItem, Boolean> <>9__35_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<DataModelItem, Boolean> <>9__37_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DataModelItem <.ctor>b__31_0(IDataModelItem x) { }

		[NullableContext(0)]
		internal bool <get_HasEquipments>b__37_0(DataModelItem x) { }

		[NullableContext(0)]
		internal bool <get_HasHero>b__33_0(DataModelItem x) { }

		[NullableContext(0)]
		internal bool <get_HasUnits>b__35_0(DataModelItem x) { }

	}

	[JsonProperty("i")]
	[SerializeField]
	public GameItemType ItemType; //Field offset: 0x10
	[JsonProperty("r")]
	[SerializeField]
	public ResourceType ResourceType; //Field offset: 0x14
	[JsonProperty("d")]
	[SerializeField]
	public string ItemID; //Field offset: 0x18
	[JsonProperty("a")]
	[SerializeField]
	public ObscuredInt Amount; //Field offset: 0x20
	[JsonProperty("e")]
	[SerializeField]
	public DataModelEquipment Equipment; //Field offset: 0x38
	[JsonProperty("pl")]
	[SerializeField]
	public PackageGenerateLoot PackageGenerateLoot; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsLimited>k__BackingField; //Field offset: 0x48
	[JsonIgnore]
	private int calculateItemOrder; //Field offset: 0x4C

	[JsonIgnore]
	[ProtoMember(4, Name = "Amount")]
	public int AmountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	private override IDataModelEquipment BlackDeck.IDataModelItem.Equipment
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelItem.GetAmount
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelItem.GetItemID
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override GameItemType BlackDeck.IDataModelItem.GetItemType
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override ResourceType BlackDeck.IDataModelItem.GetResourceType
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IPackageGenerateLoot BlackDeck.IDataModelItem.PackageGenerateLoot
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "Equipment")]
	public DataModelEquipment EquipmentProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool HasEquipments
	{
		 get { } //Length: 300
	}

	[JsonIgnore]
	public override bool HasHero
	{
		 get { } //Length: 300
	}

	[JsonIgnore]
	public override bool HasUnits
	{
		 get { } //Length: 300
	}

	[JsonIgnore]
	public override bool IsLimited
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "ItemID")]
	public string ItemIDProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override int ItemOrder
	{
		 get { } //Length: 280
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "ItemType")]
	public int ItemTypeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "PackageGenerateLoot")]
	public PackageGenerateLoot PackageGenerateLootProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "ResourceType")]
	public int ResourceTypeProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataModelItem() { }

	public DataModelItem(ILootPackage lootPackage, int count, IEnumerable<IDataModelItem> loot) { }

	public DataModelItem(IDataModelEquipment equipment, int amount) { }

	public DataModelItem(IDataModelItem other) { }

	public DataModelItem(GameItemType itemType, ResourceType resourceType, string itemID, int amount, DataModelEquipment equipment, PackageGenerateLoot packageGenerateLoot) { }

	public DataModelItem(GameItemType itemType, ResourceType resourceType, string itemID, int amount) { }

	private override IDataModelEquipment BlackDeck.IDataModelItem.get_Equipment() { }

	private override int BlackDeck.IDataModelItem.get_GetAmount() { }

	private override string BlackDeck.IDataModelItem.get_GetItemID() { }

	private override GameItemType BlackDeck.IDataModelItem.get_GetItemType() { }

	private override ResourceType BlackDeck.IDataModelItem.get_GetResourceType() { }

	private override IPackageGenerateLoot BlackDeck.IDataModelItem.get_PackageGenerateLoot() { }

	public override bool CanMerge(IDataModelItem item) { }

	private bool CanMergeType(IDataModelItem item) { }

	public DataModelItem Clone() { }

	public int get_AmountProto() { }

	public DataModelEquipment get_EquipmentProto() { }

	public override bool get_HasEquipments() { }

	public override bool get_HasHero() { }

	public override bool get_HasUnits() { }

	[CompilerGenerated]
	public override bool get_IsLimited() { }

	public string get_ItemIDProto() { }

	public override int get_ItemOrder() { }

	public int get_ItemTypeProto() { }

	public PackageGenerateLoot get_PackageGenerateLootProto() { }

	public int get_ResourceTypeProto() { }

	public void set_AmountProto(int value) { }

	public void set_EquipmentProto(DataModelEquipment value) { }

	[CompilerGenerated]
	public void set_IsLimited(bool value) { }

	public void set_ItemIDProto(string value) { }

	public void set_ItemTypeProto(int value) { }

	public void set_PackageGenerateLootProto(PackageGenerateLoot value) { }

	public void set_ResourceTypeProto(int value) { }

	public override void SetAmount(int newAmount) { }

	public override bool TryMerge(IDataModelItem item) { }

}

