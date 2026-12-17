namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class QueuedFunctionModel : PlayFabBaseModel
{
	public string ConnectionString; //Field offset: 0x10
	public string FunctionName; //Field offset: 0x18
	public string QueueName; //Field offset: 0x20

	public QueuedFunctionModel() { }

}

