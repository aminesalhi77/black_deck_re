namespace PlayFab.InsightsModels;

public class InsightsSetStorageRetentionRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public int RetentionDays; //Field offset: 0x20

	public InsightsSetStorageRetentionRequest() { }

}

