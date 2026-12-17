namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserTwitchInfo : PlayFabBaseModel
{
	public string TwitchId; //Field offset: 0x10
	public string TwitchUserName; //Field offset: 0x18

	public UserTwitchInfo() { }

}

