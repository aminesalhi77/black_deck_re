namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class LogStatement : PlayFabBaseModel
{
	public object Data; //Field offset: 0x10
	public string Level; //Field offset: 0x18
	public string Message; //Field offset: 0x20

	public LogStatement() { }

}

