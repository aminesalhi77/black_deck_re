namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class GetTreatmentAssignmentRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public GetTreatmentAssignmentRequest() { }

}

