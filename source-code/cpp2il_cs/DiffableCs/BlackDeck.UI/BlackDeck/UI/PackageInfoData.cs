namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PackageInfoData : WindowData
{
	public string PackageId; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyList<IDataModelItem> Loot; //Field offset: 0x18
	public string ShopPackId; //Field offset: 0x20
	public Color Color; //Field offset: 0x28
	public PackageInfoButtonState State; //Field offset: 0x38
	[Nullable(2)]
	public IDataModelItem LootItem; //Field offset: 0x40
	public Action<Int32> OnClick; //Field offset: 0x48
	public bool IsShop; //Field offset: 0x50

	public PackageInfoData() { }

}

