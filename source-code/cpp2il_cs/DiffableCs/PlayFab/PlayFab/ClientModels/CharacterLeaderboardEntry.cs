namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CharacterLeaderboardEntry : PlayFabBaseModel
{
	public string CharacterId; //Field offset: 0x10
	public string CharacterName; //Field offset: 0x18
	public string CharacterType; //Field offset: 0x20
	public string DisplayName; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30
	public int Position; //Field offset: 0x38
	public int StatValue; //Field offset: 0x3C

	public CharacterLeaderboardEntry() { }

}

