namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFunctionRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string FunctionName; //Field offset: 0x20

	public GetFunctionRequest() { }

}

