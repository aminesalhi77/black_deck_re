namespace Facebook.Unity.Mobile.IOS;

internal interface IIOSWrapper
{

	public void AppRequest(int requestId, string message, string actionType, string objectId, String[] to = null, int toLength = 0, string filters = "", String[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "") { }

	public void ChooseGamingContext(int requestId, string filter, int minSize, int maxSize) { }

	public void CreateGamingContext(int requestId, string playerID) { }

	public AuthenticationToken CurrentAuthenticationToken() { }

	public Profile CurrentProfile() { }

	public void FBAppEventsActivateApp() { }

	public void FBAppEventsSetLimitEventUsage(bool limitEventUsage) { }

	public void FBAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled) { }

	public string FBGetUserID() { }

	public string FBSdkVersion() { }

	public void FeedShare(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource) { }

	public void GetAppLink(int requestId) { }

	public void GetCurrentGamingContext(int requestId) { }

	public void Init(string appId, bool frictionlessRequests, string urlSuffix, string unityUserAgentSuffix) { }

	public void LogAppEvent(string logEvent, double valueToSum, int numParams, String[] paramKeys, String[] paramVals) { }

	public void LogInWithPublishPermissions(int requestId, string scope) { }

	public void LogInWithReadPermissions(int requestId, string scope) { }

	public void LogOut() { }

	public void LogPurchaseAppEvent(double logPurchase, string currency, int numParams, String[] paramKeys, String[] paramVals) { }

	public void OpenFriendFinderDialog(int requestId) { }

	public void ShareLink(int requestId, string contentURL, string contentTitle, string contentDescription, string photoURL) { }

	public void SwitchGamingContext(int requestId, string gamingContextID) { }

	public void UploadImageToMediaLibrary(int requestId, string caption, string mediaUri, bool shouldLaunchMediaDialog) { }

	public void UploadVideoToMediaLibrary(int requestId, string caption, string videoUri) { }

}

