namespace PlayFab.ExperimentationModels;

public class GetExclusionGroupTrafficResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<ExclusionGroupTrafficAllocation> TrafficAllocations; //Field offset: 0x20

	public GetExclusionGroupTrafficResult() { }

}

