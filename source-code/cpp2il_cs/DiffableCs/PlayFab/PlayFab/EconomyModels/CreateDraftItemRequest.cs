namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateDraftItemRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public CatalogItem Item; //Field offset: 0x20
	public bool Publish; //Field offset: 0x28

	public CreateDraftItemRequest() { }

}

