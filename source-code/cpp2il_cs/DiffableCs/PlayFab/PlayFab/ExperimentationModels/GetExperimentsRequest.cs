namespace PlayFab.ExperimentationModels;

public class GetExperimentsRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public Dictionary<String, String> CustomTags; //Field offset: 0x18

	public GetExperimentsRequest() { }

}

