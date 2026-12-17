namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ItemInstance : PlayFabBaseModel
{
	public string Annotation; //Field offset: 0x10
	public List<String> BundleContents; //Field offset: 0x18
	public string BundleParent; //Field offset: 0x20
	public string CatalogVersion; //Field offset: 0x28
	public Dictionary<String, String> CustomData; //Field offset: 0x30
	public string DisplayName; //Field offset: 0x38
	public Nullable<DateTime> Expiration; //Field offset: 0x40
	public string ItemClass; //Field offset: 0x50
	public string ItemId; //Field offset: 0x58
	public string ItemInstanceId; //Field offset: 0x60
	public Nullable<DateTime> PurchaseDate; //Field offset: 0x68
	public Nullable<Int32> RemainingUses; //Field offset: 0x78
	public string UnitCurrency; //Field offset: 0x80
	public uint UnitPrice; //Field offset: 0x88
	public Nullable<Int32> UsesIncrementedBy; //Field offset: 0x8C

	public ItemInstance() { }

}

