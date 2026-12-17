namespace PlayFab.ExperimentationModels;

public class GetExclusionGroupsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetExclusionGroupsRequest() { }

}

