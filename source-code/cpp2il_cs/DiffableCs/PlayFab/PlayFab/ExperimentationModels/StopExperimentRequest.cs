namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class StopExperimentRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string ExperimentId; //Field offset: 0x20

	public StopExperimentRequest() { }

}

