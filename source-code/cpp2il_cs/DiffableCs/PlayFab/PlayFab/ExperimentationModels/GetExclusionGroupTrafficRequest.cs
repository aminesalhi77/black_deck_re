namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class GetExclusionGroupTrafficRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string ExclusionGroupId; //Field offset: 0x20

	public GetExclusionGroupTrafficRequest() { }

}

