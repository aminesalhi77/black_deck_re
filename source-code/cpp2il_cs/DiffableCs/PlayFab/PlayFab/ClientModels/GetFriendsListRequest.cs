namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFriendsListRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x20
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> IncludeFacebookFriends; //Field offset: 0x28
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> IncludeSteamFriends; //Field offset: 0x2A
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x30
	public string XboxToken; //Field offset: 0x38

	public GetFriendsListRequest() { }

}

