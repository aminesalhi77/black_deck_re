namespace PlayFab.InsightsModels;

public class InsightsEmptyRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public InsightsEmptyRequest() { }

}

