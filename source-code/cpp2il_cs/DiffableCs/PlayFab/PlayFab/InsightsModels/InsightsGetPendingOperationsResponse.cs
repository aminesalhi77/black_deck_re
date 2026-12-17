namespace PlayFab.InsightsModels;

public class InsightsGetPendingOperationsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<InsightsGetOperationStatusResponse> PendingOperations; //Field offset: 0x20

	public InsightsGetPendingOperationsResponse() { }

}

