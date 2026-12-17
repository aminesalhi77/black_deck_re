namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class PlayFabDeviceUtil
{
	private static bool _needsAttribution; //Field offset: 0x0
	private static bool _gatherDeviceInfo; //Field offset: 0x1
	private static bool _gatherScreenTime; //Field offset: 0x2

	private static void _OnPlayFabLogin(UserSettings settingsForUser, string playFabId, string entityId, string entityType, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi) { }

	private static void OnGatherFail(PlayFabError error) { }

	public static void OnPlayFabLogin(PlayFabResultCommon result, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi) { }

	private static void SendDeviceInfoToPlayFab(PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi) { }

}

