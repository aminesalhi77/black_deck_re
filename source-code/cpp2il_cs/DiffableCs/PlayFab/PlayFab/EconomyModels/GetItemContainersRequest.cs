namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetItemContainersRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public string ContinuationToken; //Field offset: 0x20
	public int Count; //Field offset: 0x28
	public Dictionary<String, String> CustomTags; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x38
	public string Id; //Field offset: 0x40

	public GetItemContainersRequest() { }

}

