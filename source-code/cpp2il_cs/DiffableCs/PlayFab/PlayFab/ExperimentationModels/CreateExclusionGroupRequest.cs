namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateExclusionGroupRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Description; //Field offset: 0x20
	public string Name; //Field offset: 0x28

	public CreateExclusionGroupRequest() { }

}

