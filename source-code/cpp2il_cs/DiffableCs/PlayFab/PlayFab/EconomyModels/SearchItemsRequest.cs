namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class SearchItemsRequest : PlayFabRequestCommon
{
	public string ContinuationToken; //Field offset: 0x18
	public int Count; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string Filter; //Field offset: 0x38
	public string OrderBy; //Field offset: 0x40
	public string Search; //Field offset: 0x48
	public string Select; //Field offset: 0x50
	public StoreReference Store; //Field offset: 0x58

	public SearchItemsRequest() { }

}

