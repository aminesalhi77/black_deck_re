namespace PlayFab.CloudScriptModels;

public class ListFunctionsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public ListFunctionsRequest() { }

}

