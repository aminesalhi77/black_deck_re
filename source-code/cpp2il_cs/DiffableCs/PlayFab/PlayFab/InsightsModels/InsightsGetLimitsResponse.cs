namespace PlayFab.InsightsModels;

public class InsightsGetLimitsResponse : PlayFabResultCommon
{
	public int DefaultPerformanceLevel; //Field offset: 0x20
	public int DefaultStorageRetentionDays; //Field offset: 0x24
	public int StorageMaxRetentionDays; //Field offset: 0x28
	public int StorageMinRetentionDays; //Field offset: 0x2C
	[Nullable(1)]
	public List<InsightsPerformanceLevel> SubMeters; //Field offset: 0x30

	public InsightsGetLimitsResponse() { }

}

