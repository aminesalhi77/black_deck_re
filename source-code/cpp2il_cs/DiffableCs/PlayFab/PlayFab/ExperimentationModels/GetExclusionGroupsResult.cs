namespace PlayFab.ExperimentationModels;

public class GetExclusionGroupsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ExperimentExclusionGroup> ExclusionGroups; //Field offset: 0x20

	public GetExclusionGroupsResult() { }

}

