namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class GetEntityProfileRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<Boolean> DataAsObject; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28

	public GetEntityProfileRequest() { }

}

