namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabProfilesInstanceAPI : IPlayFabInstanceApi
{
	public readonly PlayFabApiSettings apiSettings; //Field offset: 0x10
	public readonly PlayFabAuthenticationContext authenticationContext; //Field offset: 0x18

	public PlayFabProfilesInstanceAPI(PlayFabAuthenticationContext context) { }

	public PlayFabProfilesInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context) { }

	public void ForgetAllCredentials() { }

	public void GetGlobalPolicy(GetGlobalPolicyRequest request, Action<GetGlobalPolicyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetProfile(GetEntityProfileRequest request, Action<GetEntityProfileResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetProfiles(GetEntityProfilesRequest request, Action<GetEntityProfilesResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void GetTitlePlayersFromMasterPlayerAccountIds(GetTitlePlayersFromMasterPlayerAccountIdsRequest request, Action<GetTitlePlayersFromMasterPlayerAccountIdsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public bool IsEntityLoggedIn() { }

	public void SetGlobalPolicy(SetGlobalPolicyRequest request, Action<SetGlobalPolicyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void SetProfileLanguage(SetProfileLanguageRequest request, Action<SetProfileLanguageResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public void SetProfilePolicy(SetEntityProfilePolicyRequest request, Action<SetEntityProfilePolicyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

}

