namespace PlayFab;

public static class PlayFabLocalizationAPI
{

	private static PlayFabLocalizationAPI() { }

	public static void ForgetAllCredentials() { }

	[NullableContext(1)]
	public static void GetLanguageList(GetLanguageListRequest request, Action<GetLanguageListResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public static bool IsEntityLoggedIn() { }

}

