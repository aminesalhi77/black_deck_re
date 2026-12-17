namespace PlayFab.CloudScriptModels;

public class ListHttpFunctionsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<HttpFunctionModel> Functions; //Field offset: 0x20

	public ListHttpFunctionsResult() { }

}

