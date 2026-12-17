namespace PlayFab.InsightsModels;

public class InsightsSetPerformanceRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public int PerformanceLevel; //Field offset: 0x20

	public InsightsSetPerformanceRequest() { }

}

