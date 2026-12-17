namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class HttpFunctionModel : PlayFabBaseModel
{
	public string FunctionName; //Field offset: 0x10
	public string FunctionUrl; //Field offset: 0x18

	public HttpFunctionModel() { }

}

