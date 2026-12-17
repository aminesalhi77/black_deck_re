namespace Facebook.Unity.Canvas;

internal sealed class CanvasFacebook : FacebookBase, ICanvasFacebookImplementation, IFacebook, IFacebookWindows, ICanvasFacebookResultHandler, IFacebookResultHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Callback<ResultContainer> <>9__40_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <OnFacebookAuthResponseChange>b__40_0(ResultContainer formattedResponse) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public ResultContainer result; //Field offset: 0x10
		public Callback<ResultContainer> callback; //Field offset: 0x18

		public <>c__DisplayClass47_0() { }

		internal void <FormatAuthResponse>b__0(IGraphResult r) { }

	}

	private class CanvasUIMethodCall : MethodCall<T>
	{
		private CanvasFacebook canvasImpl; //Field offset: 0x0
		private string callbackMethod; //Field offset: 0x0

		public CanvasUIMethodCall`1(CanvasFacebook canvasImpl, string methodName, string callbackMethod) { }

		public virtual void Call(MethodArguments args) { }

		private void UI(string method, MethodArguments args, FacebookDelegate<T> callback = null) { }

	}

	private string appId; //Field offset: 0x28
	private string appLinkUrl; //Field offset: 0x30
	private ICanvasJSWrapper canvasJSWrapper; //Field offset: 0x38
	private HideUnityDelegate onHideUnityDelegate; //Field offset: 0x40
	[CompilerGenerated]
	private bool <LimitEventUsage>k__BackingField; //Field offset: 0x48

	public virtual bool LimitEventUsage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public virtual string SDKName
	{
		 get { } //Length: 64
	}

	public virtual string SDKUserAgent
	{
		 get { } //Length: 680
	}

	public virtual string SDKVersion
	{
		 get { } //Length: 160
	}

	public CanvasFacebook() { }

	public CanvasFacebook(ICanvasJSWrapper canvasJSWrapper, CallbackManager callbackManager) { }

	[CompilerGenerated]
	private void <OnLoginComplete>b__37_0(ResultContainer formattedResponse) { }

	public virtual void ActivateApp(string appId) { }

	public virtual void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public virtual void AppEventsLogPurchase(float purchaseAmount, string currency, Dictionary<String, Object> parameters) { }

	public virtual void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public virtual void CancelSubscription(string productToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public virtual void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public virtual void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public virtual void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public virtual Profile CurrentProfile() { }

	public virtual void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	private static void FormatAuthResponse(ResultContainer result, Callback<ResultContainer> callback) { }

	[CompilerGenerated]
	public virtual bool get_LimitEventUsage() { }

	public virtual string get_SDKName() { }

	public virtual string get_SDKUserAgent() { }

	public virtual string get_SDKVersion() { }

	public virtual void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	private static ICanvasJSWrapper GetCanvasJSWrapper() { }

	public virtual void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public virtual void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public virtual void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public virtual void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public virtual void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public virtual void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void Init(string appId, bool cookie, bool logging, bool status, bool xfbml, string channelUrl, string authResponse, bool frictionlessRequests, string javascriptSDKLocale, bool loadDebugJSSDK, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public virtual void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void LogInWithPublishPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogInWithReadPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogOut() { }

	public virtual void OnAppRequestsComplete(ResultContainer resultContainer) { }

	public override void OnFacebookAuthResponseChange(ResultContainer resultContainer) { }

	public virtual void OnGetAppLinkComplete(ResultContainer message) { }

	public override void OnHideUnity(bool isGameShown) { }

	public virtual void OnLoginComplete(ResultContainer result) { }

	public override void OnPayComplete(ResultContainer resultContainer) { }

	public virtual void OnShareLinkComplete(ResultContainer resultContainer) { }

	public override void OnUrlResponse(string url) { }

	public virtual void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public virtual void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public virtual void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public virtual void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public virtual void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	public virtual void set_LimitEventUsage(bool value) { }

	public virtual void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public virtual void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}

