namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFilesRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public GetFilesRequest() { }

}

