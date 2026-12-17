namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerProfileRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string PlayFabId; //Field offset: 0x20
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x28

	public GetPlayerProfileRequest() { }

}

