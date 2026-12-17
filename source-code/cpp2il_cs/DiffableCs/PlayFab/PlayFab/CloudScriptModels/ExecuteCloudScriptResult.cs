namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class ExecuteCloudScriptResult : PlayFabResultCommon
{
	public int APIRequestsIssued; //Field offset: 0x20
	public ScriptExecutionError Error; //Field offset: 0x28
	public double ExecutionTimeSeconds; //Field offset: 0x30
	public string FunctionName; //Field offset: 0x38
	public object FunctionResult; //Field offset: 0x40
	public Nullable<Boolean> FunctionResultTooLarge; //Field offset: 0x48
	public int HttpRequestsIssued; //Field offset: 0x4C
	public List<LogStatement> Logs; //Field offset: 0x50
	public Nullable<Boolean> LogsTooLarge; //Field offset: 0x58
	public uint MemoryConsumedBytes; //Field offset: 0x5C
	public double ProcessorTimeSeconds; //Field offset: 0x60
	public int Revision; //Field offset: 0x68

	public ExecuteCloudScriptResult() { }

}

