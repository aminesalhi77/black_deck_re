namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFriendLeaderboardAroundPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x20
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> IncludeFacebookFriends; //Field offset: 0x28
	[Obsolete("Use 'ExternalPlatformFriends' instead", False)]
	public Nullable<Boolean> IncludeSteamFriends; //Field offset: 0x2A
	public Nullable<Int32> MaxResultsCount; //Field offset: 0x2C
	public string PlayFabId; //Field offset: 0x38
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x40
	public string StatisticName; //Field offset: 0x48
	public Nullable<Int32> Version; //Field offset: 0x50
	public string XboxToken; //Field offset: 0x58

	public GetFriendLeaderboardAroundPlayerRequest() { }

}

