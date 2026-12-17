using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels;

[Serializable]
public class GetFriendsListRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags;

	public ExternalFriendSources? ExternalPlatformFriends;

	[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
	public bool? IncludeFacebookFriends;

	[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
	public bool? IncludeSteamFriends;

	public PlayerProfileViewConstraints ProfileConstraints;

	public string XboxToken;
}
