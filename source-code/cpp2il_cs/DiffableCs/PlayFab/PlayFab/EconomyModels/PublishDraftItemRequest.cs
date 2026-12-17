namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class PublishDraftItemRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string ETag; //Field offset: 0x30
	public string Id; //Field offset: 0x38

	public PublishDraftItemRequest() { }

}

