namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFunctionResult : PlayFabResultCommon
{
	public string ConnectionString; //Field offset: 0x20
	public string FunctionUrl; //Field offset: 0x28
	public string QueueName; //Field offset: 0x30
	public string TriggerType; //Field offset: 0x38

	public GetFunctionResult() { }

}

