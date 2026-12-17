//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class NotificationExtensionManagerBridge
{

	public NotificationExtensionManagerBridge() { }

	public static void ClearLocalNotifications() { }

	public static string GetAuthorizationStatus() { }

	public static int GetLastNotificationActionIndex() { }

	public static void GetNotificationsSettings(ref int sound, ref int badges, ref int center, ref int lockScreen, ref int banners) { }

	public static int GetTextID() { }

	public static int GetTriggerTime() { }

	private static bool IsPosSet(int s, int pos) { }

	public static void ResetActionIndex() { }

	public static void TryCreateLocalNoticationWithParams(string stringTitle, string stringBody, string stringID, int seconds, string textID, string key1 = "", string val1 = "", string key2 = "", string val2 = "") { }

	public static void TryRegisterNotifications(bool ignoreBeforeIOS12) { }

}

