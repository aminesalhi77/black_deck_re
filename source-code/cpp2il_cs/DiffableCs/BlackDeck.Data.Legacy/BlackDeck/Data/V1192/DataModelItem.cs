namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelItem
{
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
	public int Amount; //Field offset: 0x20
	[JsonProperty("e")]
	[SerializeField]
	public DataModelEquipment Equipment; //Field offset: 0x28
	[JsonProperty("pl")]
	[SerializeField]
	public PackageGenerateLoot PackageGenerateLoot; //Field offset: 0x30

	public DataModelItem() { }

	public DataModelItem(GameItemType itemType, ResourceType resourceType, string itemID, int amount, bool isNFT = false) { }

	public DataModelItem(GameItemType itemType, ResourceType resourceType, string itemID, int amount, DataModelEquipment equipment, PackageGenerateLoot packageGenerateLoot) { }

	public DataModelItem(DataModelItem other) { }

	public DataModelItem(DataModelEquipment equipment, int amount) { }

}

