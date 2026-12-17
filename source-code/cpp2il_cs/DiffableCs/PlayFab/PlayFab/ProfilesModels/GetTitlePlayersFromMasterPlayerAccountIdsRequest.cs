namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class GetTitlePlayersFromMasterPlayerAccountIdsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<String> MasterPlayerAccountIds; //Field offset: 0x20
	public string TitleId; //Field offset: 0x28

	public GetTitlePlayersFromMasterPlayerAccountIdsRequest() { }

}

