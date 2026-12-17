namespace PlayFab.ExperimentationModels;

public class GetExperimentsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<Experiment> Experiments; //Field offset: 0x20

	public GetExperimentsResult() { }

}

