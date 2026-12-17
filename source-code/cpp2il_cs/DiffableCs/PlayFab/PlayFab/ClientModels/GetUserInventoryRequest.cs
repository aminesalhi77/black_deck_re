namespace PlayFab.ClientModels;

public class GetUserInventoryRequest : PlayFabRequestCommon
{
	public bool IsAll; //Field offset: 0x18
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x20

	public GetUserInventoryRequest() { }

}

