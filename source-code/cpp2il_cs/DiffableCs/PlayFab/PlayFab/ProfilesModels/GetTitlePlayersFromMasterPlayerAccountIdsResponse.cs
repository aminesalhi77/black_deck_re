namespace PlayFab.ProfilesModels;

[Nullable(0)]
[NullableContext(1)]
public class GetTitlePlayersFromMasterPlayerAccountIdsResponse : PlayFabResultCommon
{
	public string TitleId; //Field offset: 0x20
	public Dictionary<String, EntityKey> TitlePlayerAccounts; //Field offset: 0x28

	public GetTitlePlayersFromMasterPlayerAccountIdsResponse() { }

}

