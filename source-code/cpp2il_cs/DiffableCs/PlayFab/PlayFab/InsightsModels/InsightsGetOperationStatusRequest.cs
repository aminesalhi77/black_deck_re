namespace PlayFab.InsightsModels;

[Nullable(0)]
[NullableContext(1)]
public class InsightsGetOperationStatusRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string OperationId; //Field offset: 0x20

	public InsightsGetOperationStatusRequest() { }

}

