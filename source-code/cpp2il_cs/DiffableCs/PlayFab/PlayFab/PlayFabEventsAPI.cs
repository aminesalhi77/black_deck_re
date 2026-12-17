namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public static class PlayFabEventsAPI
{

	private static PlayFabEventsAPI() { }

	public static void ForgetAllCredentials() { }

	public static bool IsEntityLoggedIn() { }

	public static void WriteEvents(WriteEventsRequest request, Action<WriteEventsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

	public static void WriteTelemetryEvents(WriteEventsRequest request, Action<WriteEventsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<String, String> extraHeaders = null) { }

}

