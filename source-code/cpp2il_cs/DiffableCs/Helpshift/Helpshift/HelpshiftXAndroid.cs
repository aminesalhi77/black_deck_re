namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftXAndroid
{
	private AndroidJavaClass jc; //Field offset: 0x10
	private AndroidJavaObject currentActivity; //Field offset: 0x18
	private AndroidJavaObject application; //Field offset: 0x20
	private AndroidJavaClass hsUnityApiClass; //Field offset: 0x28

	public HelpshiftXAndroid() { }

	public void AddUserIdentities(string identitiesJwt) { }

	public void AddUserTrail(string trail) { }

	public void ClearAnonymousUserOnLogin(bool shouldClear) { }

	public void ClearBreadcrumbs() { }

	public void CloseSession() { }

	public void HandleProactiveLink(string proactiveLink) { }

	public void HandlePushNotification(Dictionary<String, Object> pushNotificationData) { }

	public void Install(string appId, string domain, Dictionary<String, Object> configMap) { }

	public void LeaveBreadcrumb(string breadcrumb) { }

	public bool Login(Dictionary<String, String> userData) { }

	public void LoginWithIdentities(string identitiesJwt, Dictionary<String, Object> loginConfigMap, IHelpshiftUserLoginEventListener helpshiftUserLoginEventListener) { }

	public void Logout() { }

	public void RegisterPushToken(string deviceToken) { }

	public void RequestUnreadMessageCount(bool shouldFetchFromServer) { }

	private string SerializeMap(Dictionary<String, Object> configMap) { }

	public void SetHelpshiftEventsListener(IHelpshiftEventsListener eventsListener) { }

	public void SetHelpshiftProactiveConfigCollector(IHelpshiftProactiveAPIConfigCollector eventsListener) { }

	public void SetSDKLanguage(string locale) { }

	public void ShowConversation(Dictionary<String, Object> configMap) { }

	public void ShowFAQs(Dictionary<String, Object> configMap) { }

	public void ShowFAQSection(string sectionId, Dictionary<String, Object> configMap) { }

	public void ShowSingleFAQ(string faqId, Dictionary<String, Object> configMap) { }

	public void UpdateAppAttributes(Dictionary<String, Object> appAttributesConfigMap) { }

	public void UpdateMasterAttributes(Dictionary<String, Object> masterAttributesConfigMap) { }

}

