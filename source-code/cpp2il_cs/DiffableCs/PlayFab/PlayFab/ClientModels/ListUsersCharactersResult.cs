namespace PlayFab.ClientModels;

public class ListUsersCharactersResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<CharacterResult> Characters; //Field offset: 0x20

	public ListUsersCharactersResult() { }

}

