using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels;

[Serializable]
public class FindFriendLobbiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags;

	[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
	public bool? ExcludeFacebookFriends;

	[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
	public bool? ExcludeSteamFriends;

	public ExternalFriendSources? ExternalPlatformFriends;

	public string Filter;

	public string OrderBy;

	public PaginationRequest Pagination;

	public string XboxToken;
}
