namespace PlayFab.ExperimentationModels;

public class CreateExperimentResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string ExperimentId; //Field offset: 0x20

	public CreateExperimentResult() { }

}

