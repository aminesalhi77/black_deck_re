namespace PlayFab.CloudScriptModels;

public class ListFunctionsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<FunctionModel> Functions; //Field offset: 0x20

	public ListFunctionsResult() { }

}

