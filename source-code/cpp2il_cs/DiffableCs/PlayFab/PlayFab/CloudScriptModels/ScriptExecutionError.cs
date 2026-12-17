namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class ScriptExecutionError : PlayFabBaseModel
{
	public string Error; //Field offset: 0x10
	public string Message; //Field offset: 0x18
	public string StackTrace; //Field offset: 0x20

	public ScriptExecutionError() { }

}

