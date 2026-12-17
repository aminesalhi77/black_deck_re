namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class RegisterQueuedFunctionRequest : PlayFabRequestCommon
{
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string FunctionName; //Field offset: 0x28
	public string QueueName; //Field offset: 0x30

	public RegisterQueuedFunctionRequest() { }

}

