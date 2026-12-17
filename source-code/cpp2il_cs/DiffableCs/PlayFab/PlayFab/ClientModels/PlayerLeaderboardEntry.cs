namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PlayerLeaderboardEntry : PlayFabBaseModel
{
	public string DisplayName; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18
	public int Position; //Field offset: 0x20
	public PlayerProfileModel Profile; //Field offset: 0x28
	public int StatValue; //Field offset: 0x30

	public PlayerLeaderboardEntry() { }

}

