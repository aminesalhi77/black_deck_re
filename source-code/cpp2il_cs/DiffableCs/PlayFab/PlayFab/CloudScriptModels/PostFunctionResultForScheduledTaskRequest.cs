namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class PostFunctionResultForScheduledTaskRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x28
	public NameIdentifier ScheduledTaskId; //Field offset: 0x30

	public PostFunctionResultForScheduledTaskRequest() { }

}

