namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class FindFriendLobbiesRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> ExcludeFacebookFriends; //Field offset: 0x20
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> ExcludeSteamFriends; //Field offset: 0x22
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x24
	public string Filter; //Field offset: 0x30
	public string OrderBy; //Field offset: 0x38
	public PaginationRequest Pagination; //Field offset: 0x40
	public string XboxToken; //Field offset: 0x48

	public FindFriendLobbiesRequest() { }

}

