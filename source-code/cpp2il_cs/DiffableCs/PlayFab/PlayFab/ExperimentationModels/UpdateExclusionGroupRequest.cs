namespace PlayFab.ExperimentationModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateExclusionGroupRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string Description; //Field offset: 0x20
	public string ExclusionGroupId; //Field offset: 0x28
	public string Name; //Field offset: 0x30

	public UpdateExclusionGroupRequest() { }

}

