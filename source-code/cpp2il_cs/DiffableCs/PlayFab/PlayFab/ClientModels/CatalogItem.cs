namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogItem : PlayFabBaseModel
{
	public CatalogItemBundleInfo Bundle; //Field offset: 0x10
	public bool CanBecomeCharacter; //Field offset: 0x18
	public string CatalogVersion; //Field offset: 0x20
	public CatalogItemConsumableInfo Consumable; //Field offset: 0x28
	public CatalogItemContainerInfo Container; //Field offset: 0x30
	public string CustomData; //Field offset: 0x38
	public string Description; //Field offset: 0x40
	public string DisplayName; //Field offset: 0x48
	public int InitialLimitedEditionCount; //Field offset: 0x50
	public bool IsLimitedEdition; //Field offset: 0x54
	public bool IsStackable; //Field offset: 0x55
	public bool IsTradable; //Field offset: 0x56
	public string ItemClass; //Field offset: 0x58
	public string ItemId; //Field offset: 0x60
	public string ItemImageUrl; //Field offset: 0x68
	public Dictionary<String, UInt32> RealCurrencyPrices; //Field offset: 0x70
	public List<String> Tags; //Field offset: 0x78
	public Dictionary<String, UInt32> VirtualCurrencyPrices; //Field offset: 0x80

	public CatalogItem() { }

}

