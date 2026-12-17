namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogItem : PlayFabBaseModel
{
	public List<CatalogAlternateId> AlternateIds; //Field offset: 0x10
	public List<Content> Contents; //Field offset: 0x18
	public string ContentType; //Field offset: 0x20
	public Nullable<DateTime> CreationDate; //Field offset: 0x28
	public EntityKey CreatorEntity; //Field offset: 0x38
	public List<DeepLink> DeepLinks; //Field offset: 0x40
	public Dictionary<String, String> Description; //Field offset: 0x48
	public object DisplayProperties; //Field offset: 0x50
	public string DisplayVersion; //Field offset: 0x58
	public Nullable<DateTime> EndDate; //Field offset: 0x60
	public string ETag; //Field offset: 0x70
	public string Id; //Field offset: 0x78
	public List<Image> Images; //Field offset: 0x80
	public Nullable<Boolean> IsHidden; //Field offset: 0x88
	public List<CatalogItemReference> ItemReferences; //Field offset: 0x90
	public Dictionary<String, KeywordSet> Keywords; //Field offset: 0x98
	public Nullable<DateTime> LastModifiedDate; //Field offset: 0xA0
	public ModerationState Moderation; //Field offset: 0xB0
	public List<String> Platforms; //Field offset: 0xB8
	public CatalogPriceOptions PriceOptions; //Field offset: 0xC0
	public Rating Rating; //Field offset: 0xC8
	public Nullable<DateTime> StartDate; //Field offset: 0xD0
	public StoreDetails StoreDetails; //Field offset: 0xE0
	public List<String> Tags; //Field offset: 0xE8
	public Dictionary<String, String> Title; //Field offset: 0xF0
	public string Type; //Field offset: 0xF8

	public CatalogItem() { }

}

