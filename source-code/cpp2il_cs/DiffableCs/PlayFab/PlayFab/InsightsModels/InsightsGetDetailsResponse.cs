namespace PlayFab.InsightsModels;

[Nullable(0)]
[NullableContext(1)]
public class InsightsGetDetailsResponse : PlayFabResultCommon
{
	public uint DataUsageMb; //Field offset: 0x20
	public string ErrorMessage; //Field offset: 0x28
	public InsightsGetLimitsResponse Limits; //Field offset: 0x30
	public List<InsightsGetOperationStatusResponse> PendingOperations; //Field offset: 0x38
	public int PerformanceLevel; //Field offset: 0x40
	public int RetentionDays; //Field offset: 0x44

	public InsightsGetDetailsResponse() { }

}

