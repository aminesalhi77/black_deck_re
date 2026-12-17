namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ExecuteCloudScriptRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string FunctionName; //Field offset: 0x20
	public object FunctionParameter; //Field offset: 0x28
	public Nullable<Boolean> GeneratePlayStreamEvent; //Field offset: 0x30
	public Nullable<CloudScriptRevisionOption> RevisionSelection; //Field offset: 0x34
	public Nullable<Int32> SpecificRevision; //Field offset: 0x3C

	public ExecuteCloudScriptRequest() { }

}

