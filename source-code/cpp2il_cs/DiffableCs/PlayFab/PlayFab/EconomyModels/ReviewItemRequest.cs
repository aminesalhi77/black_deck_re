namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class ReviewItemRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string Id; //Field offset: 0x30
	public Review Review; //Field offset: 0x38

	public ReviewItemRequest() { }

}

