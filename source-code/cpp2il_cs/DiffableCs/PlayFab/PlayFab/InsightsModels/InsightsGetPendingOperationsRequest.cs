namespace PlayFab.InsightsModels;

[Nullable(0)]
[NullableContext(1)]
public class InsightsGetPendingOperationsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string OperationType; //Field offset: 0x20

	public InsightsGetPendingOperationsRequest() { }

}

