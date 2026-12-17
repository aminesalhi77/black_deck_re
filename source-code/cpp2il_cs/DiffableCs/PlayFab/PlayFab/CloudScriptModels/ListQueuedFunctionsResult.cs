namespace PlayFab.CloudScriptModels;

public class ListQueuedFunctionsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<QueuedFunctionModel> Functions; //Field offset: 0x20

	public ListQueuedFunctionsResult() { }

}

