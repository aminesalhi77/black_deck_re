namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class FriendInfo : PlayFabBaseModel
{
	public UserFacebookInfo FacebookInfo; //Field offset: 0x10
	public string FriendPlayFabId; //Field offset: 0x18
	public UserGameCenterInfo GameCenterInfo; //Field offset: 0x20
	public PlayerProfileModel Profile; //Field offset: 0x28
	public UserPsnInfo PSNInfo; //Field offset: 0x30
	public UserSteamInfo SteamInfo; //Field offset: 0x38
	public List<String> Tags; //Field offset: 0x40
	public string TitleDisplayName; //Field offset: 0x48
	public string Username; //Field offset: 0x50
	public UserXboxInfo XboxInfo; //Field offset: 0x58

	public FriendInfo() { }

}

