namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserAccountInfo : PlayFabBaseModel
{
	public UserAndroidDeviceInfo AndroidDeviceInfo; //Field offset: 0x10
	public UserAppleIdInfo AppleAccountInfo; //Field offset: 0x18
	public DateTime Created; //Field offset: 0x20
	public UserCustomIdInfo CustomIdInfo; //Field offset: 0x28
	public UserFacebookInfo FacebookInfo; //Field offset: 0x30
	public UserFacebookInstantGamesIdInfo FacebookInstantGamesIdInfo; //Field offset: 0x38
	public UserGameCenterInfo GameCenterInfo; //Field offset: 0x40
	public UserGoogleInfo GoogleInfo; //Field offset: 0x48
	public UserGooglePlayGamesInfo GooglePlayGamesInfo; //Field offset: 0x50
	public UserIosDeviceInfo IosDeviceInfo; //Field offset: 0x58
	public UserKongregateInfo KongregateInfo; //Field offset: 0x60
	public UserNintendoSwitchAccountIdInfo NintendoSwitchAccountInfo; //Field offset: 0x68
	public UserNintendoSwitchDeviceIdInfo NintendoSwitchDeviceIdInfo; //Field offset: 0x70
	public List<UserOpenIdInfo> OpenIdInfo; //Field offset: 0x78
	public string PlayFabId; //Field offset: 0x80
	public UserPrivateAccountInfo PrivateInfo; //Field offset: 0x88
	public UserPsnInfo PsnInfo; //Field offset: 0x90
	public UserSteamInfo SteamInfo; //Field offset: 0x98
	public UserTitleInfo TitleInfo; //Field offset: 0xA0
	public UserTwitchInfo TwitchInfo; //Field offset: 0xA8
	public string Username; //Field offset: 0xB0
	public UserXboxInfo XboxInfo; //Field offset: 0xB8

	public UserAccountInfo() { }

}

