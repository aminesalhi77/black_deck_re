namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class PostFunctionResultForEntityTriggeredActionRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x28

	public PostFunctionResultForEntityTriggeredActionRequest() { }

}

