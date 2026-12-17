namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class ReportPlayerClientRequest : PlayFabRequestCommon
{
	public string Comment; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string ReporteeId; //Field offset: 0x28

	public ReportPlayerClientRequest() { }

}

