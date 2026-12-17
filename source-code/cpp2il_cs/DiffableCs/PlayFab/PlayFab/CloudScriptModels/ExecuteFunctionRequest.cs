namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class ExecuteFunctionRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string FunctionName; //Field offset: 0x28
	public object FunctionParameter; //Field offset: 0x30
	public Nullable<Boolean> GeneratePlayStreamEvent; //Field offset: 0x38

	public ExecuteFunctionRequest() { }

}

