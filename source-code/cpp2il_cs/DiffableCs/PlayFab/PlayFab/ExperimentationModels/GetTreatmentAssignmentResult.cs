namespace PlayFab.ExperimentationModels;

public class GetTreatmentAssignmentResult : PlayFabResultCommon
{
	[Nullable(1)]
	public TreatmentAssignment TreatmentAssignment; //Field offset: 0x20

	public GetTreatmentAssignmentResult() { }

}

