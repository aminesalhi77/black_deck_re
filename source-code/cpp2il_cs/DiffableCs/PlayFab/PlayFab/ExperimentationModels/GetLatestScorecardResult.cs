namespace PlayFab.ExperimentationModels;

public class GetLatestScorecardResult : PlayFabResultCommon
{
	[Nullable(1)]
	public Scorecard Scorecard; //Field offset: 0x20

	public GetLatestScorecardResult() { }

}

