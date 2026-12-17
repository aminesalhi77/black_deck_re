namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftSdk
{
	private const string PLUGIN_VERSION = "10.4.0"; //Field offset: 0x0
	public const string ENABLE_LOGGING = "enableLogging"; //Field offset: 0x0
	public const string ENABLE_INAPP_NOTIFICATION = "enableInAppNotification"; //Field offset: 0x0
	public const string SCREEN_ORIENTATION = "screenOrientation"; //Field offset: 0x0
	public const string NOTIFICATION_SOUND_ID = "notificationSoundId"; //Field offset: 0x0
	public const string NOTIFICATION_CHANNEL_ID = "notificationChannelId"; //Field offset: 0x0
	public const string NOTIFICATION_ICON = "notificationIcon"; //Field offset: 0x0
	public const string NOTIFICATION_LARGE_ICON = "notificationLargeIcon"; //Field offset: 0x0
	private static HelpshiftSdk instance; //Field offset: 0x0
	private static HelpshiftXAndroid nativeSdk; //Field offset: 0x8

	private HelpshiftSdk() { }

	public void AddUserIdentities(string identitiesJwt) { }

	public void AddUserTrail(string trail) { }

	public void ClearAnonymousUserOnLogin(bool shouldClear) { }

	[Obsolete("ClearAnonymousUserOnLogin is deprecated, please use ClearAnonymousUserOnLogin(Boolean clearAnonymousUser) instead.")]
	public void ClearAnonymousUserOnLogin() { }

	public void ClearBreadcrumbs() { }

	public void CloseSession() { }

	public static HelpshiftSdk GetInstance() { }

	public void HandleProactiveLink(string proactiveLink) { }

	public void HandlePushNotification(Dictionary<String, Object> pushNotificationData) { }

	public void Install(string appId, string domainName, Dictionary<String, Object> config = null) { }

	public void LeaveBreadcrumb(string breadcrumb) { }

	public bool Login(Dictionary<String, String> userData) { }

	public void LoginWithIdentity(string identitiesJwt, Dictionary<String, Object> loginConfig, IHelpshiftUserLoginEventListener helpshiftUserLoginEventListener) { }

	public void Logout() { }

	public void RegisterPushToken(string token) { }

	public void RequestUnreadMessageCount(bool shouldFetchFromServer) { }

	public string SdkVersion() { }

	public void SetHelpshiftEventsListener(IHelpshiftEventsListener eventsListener) { }

	public void SetHelpshiftProactiveConfigCollector(IHelpshiftProactiveAPIConfigCollector eventsListener) { }

	public void SetSDKLanguage(string locale) { }

	public void ShowConversation(Dictionary<String, Object> configMap = null) { }

	public void ShowFAQs(Dictionary<String, Object> configMap = null) { }

	public void ShowFAQSection(string sectionId, Dictionary<String, Object> configMap = null) { }

	public void ShowSingleFAQ(string faqId, Dictionary<String, Object> configMap = null) { }

	public void UpdateAppAttributes(Dictionary<String, Object> attritbutes) { }

	public void UpdateMasterAttributes(Dictionary<String, Object> attritbutes) { }

}

