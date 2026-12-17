namespace GooglePlayGames;

[Nullable(0)]
[NullableContext(1)]
public static class GameInfo
{
	private const string UnescapedApplicationId = "APP_ID"; //Field offset: 0x0
	private const string UnescapedIosClientId = "IOS_CLIENTID"; //Field offset: 0x0
	private const string UnescapedWebClientId = "WEB_CLIENTID"; //Field offset: 0x0
	private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID"; //Field offset: 0x0
	public const string ApplicationId = "243643341012"; //Field offset: 0x0
	public const string IosClientId = "__IOS_CLIENTID__"; //Field offset: 0x0
	public const string WebClientId = "243643341012-f10cr4esio08sn2vsllhmvg2sqju9uot.apps.googleusercontent.com"; //Field offset: 0x0
	public const string NearbyConnectionServiceId = ""; //Field offset: 0x0

	public static bool ApplicationIdInitialized() { }

	public static bool IosClientIdInitialized() { }

	public static bool NearbyConnectionsInitialized() { }

	private static string ToEscapedToken(string token) { }

	public static bool WebClientIdInitialized() { }

}

