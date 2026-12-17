namespace PlayFab.ClientModels;

public class ListUsersCharactersRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string PlayFabId; //Field offset: 0x18

	public ListUsersCharactersRequest() { }

}

