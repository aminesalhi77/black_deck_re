namespace Facebook.Unity.Windows;

internal sealed class WindowsFacebook : FacebookBase, IWindowsFacebookImplementation, IFacebook, IFacebookWindows, IFacebookResultHandler
{
	private string appId; //Field offset: 0x28
	private IWindowsWrapper windowsWrapper; //Field offset: 0x30
	[CompilerGenerated]
	private bool <LimitEventUsage>k__BackingField; //Field offset: 0x38

	public virtual bool LimitEventUsage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public virtual bool LoggedIn
	{
		 get { } //Length: 164
	}

	public virtual string SDKName
	{
		 get { } //Length: 64
	}

	public virtual string SDKVersion
	{
		 get { } //Length: 64
	}

	public WindowsFacebook() { }

	public WindowsFacebook(IWindowsWrapper windowsWrapper, CallbackManager callbackManager) { }

	public virtual void ActivateApp(string appId = null) { }

	public virtual void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public virtual void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public virtual void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public virtual void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public virtual void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public virtual void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public virtual void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public virtual Profile CurrentProfile() { }

	public override void Deinit() { }

	public virtual void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	[CompilerGenerated]
	public virtual bool get_LimitEventUsage() { }

	public virtual bool get_LoggedIn() { }

	public virtual string get_SDKName() { }

	public virtual string get_SDKVersion() { }

	public virtual void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public virtual void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public virtual void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public virtual void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public virtual void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public virtual void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public virtual void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	private static IWindowsWrapper GetWindowsWrapper() { }

	public void Init(string appId, string clientToken, HideUnityDelegate hideUnityDelegate, InitDelegate onInitComplete) { }

	public virtual void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void LogInWithPublishPermissions(IEnumerable<String> scope, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogInWithReadPermissions(IEnumerable<String> scope, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogOut() { }

	public virtual void OnAppRequestsComplete(ResultContainer resultContainer) { }

	public virtual void OnGetAppLinkComplete(ResultContainer resultContainer) { }

	public virtual void OnLoginComplete(ResultContainer resultContainer) { }

	public virtual void OnShareLinkComplete(ResultContainer resultContainer) { }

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

	public override void Tick() { }

	public override void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

}

