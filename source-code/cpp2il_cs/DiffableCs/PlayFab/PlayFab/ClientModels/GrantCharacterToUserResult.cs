namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GrantCharacterToUserResult : PlayFabResultCommon
{
	public string CharacterId; //Field offset: 0x20
	public string CharacterType; //Field offset: 0x28
	public bool Result; //Field offset: 0x30

	public GrantCharacterToUserResult() { }

}

