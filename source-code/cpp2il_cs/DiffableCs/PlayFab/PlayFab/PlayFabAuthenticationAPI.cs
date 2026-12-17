namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public static class PlayFabAuthenticationAPI
{

	private static PlayFabAuthenticationAPI() { }

	public static void AuthenticateGameServerWithCustomId(AuthenticateCustomIdRequest request, Action<AuthenticateCustomIdResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public static void Delete(DeleteRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public static void ForgetAllCredentials() { }

	public static void GetEntityToken(GetEntityTokenRequest request, Action<GetEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public static bool IsEntityLoggedIn() { }

	public static void ValidateEntityToken(ValidateEntityTokenRequest request, Action<ValidateEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

}

