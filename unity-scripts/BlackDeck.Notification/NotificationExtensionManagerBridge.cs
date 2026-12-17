public class NotificationExtensionManagerBridge
{
	public static void TryRegisterNotifications(bool ignoreBeforeIOS12)
	{
	}

	public static int GetLastNotificationActionIndex()
	{
		return 0;
	}

	public static void TryCreateLocalNoticationWithParams(string stringTitle, string stringBody, string stringID, int seconds, string textID, string key1 = "", string val1 = "", string key2 = "", string val2 = "")
	{
	}

	public static void ClearLocalNotifications()
	{
	}

	public static void ResetActionIndex()
	{
	}

	public static string GetAuthorizationStatus()
	{
		return null;
	}

	public static void GetNotificationsSettings(ref int sound, ref int badges, ref int center, ref int lockScreen, ref int banners)
	{
	}

	private static bool IsPosSet(int s, int pos)
	{
		return false;
	}

	public static int GetTextID()
	{
		return 0;
	}

	public static int GetTriggerTime()
	{
		return 0;
	}
}
