namespace Facebook.Unity;

internal abstract class FacebookBase : IFacebookImplementation, IFacebook, IFacebookWindows, IFacebookResultHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__41_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateAppRequestArgs>b__41_0(string toWhom) { }

	}

	private InitDelegate onInitCompleteDelegate; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Initialized>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CallbackManager <CallbackManager>k__BackingField; //Field offset: 0x20

	protected private CallbackManager CallbackManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool Initialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public abstract bool LimitEventUsage
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public override bool LoggedIn
	{
		 get { } //Length: 160
	}

	public abstract string SDKName
	{
		 get { } //Length: 0
	}

	public override string SDKUserAgent
	{
		 get { } //Length: 72
	}

	public abstract string SDKVersion
	{
		 get { } //Length: 0
	}

	protected FacebookBase(CallbackManager callbackManager) { }

	[CompilerGenerated]
	private void <OnInitComplete>b__35_0(ILoginResult result) { }

	public abstract void ActivateApp(string appId = null) { }

	public override void API(string query, HttpMethod method, WWWForm formData, FacebookDelegate<IGraphResult> callback) { }

	public override void API(string query, HttpMethod method, IDictionary<String, String> formData, FacebookDelegate<IGraphResult> callback) { }

	public abstract void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public abstract void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public abstract void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public abstract void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public abstract void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	private IDictionary<String, String> CopyByValue(IDictionary<String, String> data) { }

	public abstract void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public abstract void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public abstract Profile CurrentProfile() { }

	public abstract void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public abstract void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	[CompilerGenerated]
	protected CallbackManager get_CallbackManager() { }

	[CompilerGenerated]
	public override bool get_Initialized() { }

	public abstract bool get_LimitEventUsage() { }

	public override bool get_LoggedIn() { }

	public abstract string get_SDKName() { }

	public override string get_SDKUserAgent() { }

	public abstract string get_SDKVersion() { }

	public abstract void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public abstract void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public abstract void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	private Uri GetGraphUrl(string query) { }

	public abstract void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public abstract void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public abstract void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public abstract void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public abstract void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public override void Init(InitDelegate onInitComplete) { }

	public abstract void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public abstract void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public abstract void LogInWithPublishPermissions(IEnumerable<String> scope, FacebookDelegate<ILoginResult> callback) { }

	public abstract void LogInWithReadPermissions(IEnumerable<String> scope, FacebookDelegate<ILoginResult> callback) { }

	public override void LogOut() { }

	public abstract void OnAppRequestsComplete(ResultContainer resultContainer) { }

	protected override void OnAuthResponse(LoginResult result) { }

	public abstract void OnGetAppLinkComplete(ResultContainer resultContainer) { }

	public override void OnInitComplete(ResultContainer resultContainer) { }

	public abstract void OnLoginComplete(ResultContainer resultContainer) { }

	public override void OnLogoutComplete(ResultContainer resultContainer) { }

	public abstract void OnShareLinkComplete(ResultContainer resultContainer) { }

	public abstract void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public abstract void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public abstract void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public abstract void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public abstract void PurchaseSubscription(string productToken, FacebookDelegate<ISubscriptionResult> callback) { }

	public abstract void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	private void set_CallbackManager(CallbackManager value) { }

	[CompilerGenerated]
	public override void set_Initialized(bool value) { }

	public abstract void set_LimitEventUsage(bool value) { }

	public abstract void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public abstract void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public abstract void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public abstract void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public abstract void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	public abstract void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public override void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	protected void ValidateAppRequestArgs(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to = null, IEnumerable<Object> filters = null, IEnumerable<String> excludeIds = null, Nullable<Int32> maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null) { }

}

