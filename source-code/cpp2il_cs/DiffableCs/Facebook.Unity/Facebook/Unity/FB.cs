namespace Facebook.Unity;

public sealed class FB : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public string appId; //Field offset: 0x10
		public HideUnityDelegate onHideUnity; //Field offset: 0x18
		public InitDelegate onInitComplete; //Field offset: 0x20
		public bool cookie; //Field offset: 0x28
		public bool logging; //Field offset: 0x29
		public bool status; //Field offset: 0x2A
		public bool xfbml; //Field offset: 0x2B
		public string authResponse; //Field offset: 0x30
		public bool frictionlessRequests; //Field offset: 0x38
		public string javascriptSDKLocale; //Field offset: 0x40
		public string clientToken; //Field offset: 0x48

		public <>c__DisplayClass36_0() { }

		internal void <Init>b__0() { }

		internal void <Init>b__1() { }

		internal void <Init>b__2() { }

		internal void <Init>b__3() { }

		internal void <Init>b__4() { }

		internal void <Init>b__5() { }

	}

	public abstract class CompiledFacebookLoader : MonoBehaviour
	{

		protected abstract FacebookGameObject FBGameObject
		{
			 get { } //Length: 0
		}

		protected CompiledFacebookLoader() { }

		protected abstract FacebookGameObject get_FBGameObject() { }

		public void Start() { }

	}

	internal sealed class Mobile
	{

		private static IMobileFacebook MobileFacebookImpl
		{
			private get { } //Length: 184
		}

		private static IMobileFacebook get_MobileFacebookImpl() { }

		public static bool IsImplicitPurchaseLoggingEnabled() { }

		public static void SetAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled) { }

	}

	private sealed class OnDLLLoaded : MulticastDelegate
	{

		public OnDLLLoaded(object object, IntPtr method) { }

		public override void Invoke() { }

	}

	private const string DefaultJSSDKLocale = "en_US"; //Field offset: 0x0
	private static IFacebook facebook; //Field offset: 0x0
	private static bool isInitCalled; //Field offset: 0x8
	private static string facebookDomain; //Field offset: 0x10
	private static string gamingDomain; //Field offset: 0x18
	private static string graphApiVersion; //Field offset: 0x20
	[CompilerGenerated]
	private static string <AppId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static string <ClientToken>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static OnDLLLoaded <OnDLLLoadedDelegate>k__BackingField; //Field offset: 0x38

	public private static string AppId
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public private static string ClientToken
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	internal static string FacebookDomain
	{
		internal get { } //Length: 240
		internal set { } //Length: 96
	}

	internal static IFacebook FacebookImpl
	{
		internal get { } //Length: 192
		internal set { } //Length: 104
	}

	public static string GraphApiVersion
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	public static bool IsInitialized
	{
		 get { } //Length: 248
	}

	public static bool IsLoggedIn
	{
		 get { } //Length: 240
	}

	public static bool LimitAppEventUsage
	{
		 get { } //Length: 248
		 set { } //Length: 252
	}

	private static OnDLLLoaded OnDLLLoadedDelegate
	{
		[CompilerGenerated]
		private get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static FB() { }

	public FB() { }

	public static void ActivateApp() { }

	public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback, WWWForm formData) { }

	public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback = null, IDictionary<String, String> formData = null) { }

	public static void AppRequest(string message, IEnumerable<String> to = null, IEnumerable<Object> filters = null, IEnumerable<String> excludeIds = null, Nullable<Int32> maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null) { }

	public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<Object> filters = null, IEnumerable<String> excludeIds = null, Nullable<Int32> maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null) { }

	public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<String> to, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null) { }

	public static void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public static void ClearAppLink() { }

	public static void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public static void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public static void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public static Profile CurrentProfile() { }

	public static void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public static void FeedShare(string toId = "", Uri link = null, string linkName = "", string linkCaption = "", string linkDescription = "", Uri picture = null, string mediaSource = "", FacebookDelegate<IShareResult> callback = null) { }

	[CompilerGenerated]
	public static string get_AppId() { }

	[CompilerGenerated]
	public static string get_ClientToken() { }

	internal static string get_FacebookDomain() { }

	internal static IFacebook get_FacebookImpl() { }

	public static string get_GraphApiVersion() { }

	public static bool get_IsInitialized() { }

	public static bool get_IsLoggedIn() { }

	public static bool get_LimitAppEventUsage() { }

	[CompilerGenerated]
	private static OnDLLLoaded get_OnDLLLoadedDelegate() { }

	public static void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public static void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public static void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public static void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public static void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public static void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public static void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public static void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public static void Init(InitDelegate onInitComplete = null, HideUnityDelegate onHideUnity = null, string authResponse = null) { }

	public static void Init(string appId, string clientToken = null, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, string authResponse = null, string javascriptSDKLocale = "en_US", HideUnityDelegate onHideUnity = null, InitDelegate onInitComplete = null) { }

	public static void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public static void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public static void LogAppEvent(string logEvent, Nullable<Single> valueToSum = null, Dictionary<String, Object> parameters = null) { }

	public static void LogInWithPublishPermissions(IEnumerable<String> permissions = null, FacebookDelegate<ILoginResult> callback = null) { }

	public static void LogInWithReadPermissions(IEnumerable<String> permissions = null, FacebookDelegate<ILoginResult> callback = null) { }

	public static void LogOut() { }

	public static void LogPurchase(float logPurchase, string currency = null, Dictionary<String, Object> parameters = null) { }

	public static void LogPurchase(decimal logPurchase, string currency = null, Dictionary<String, Object> parameters = null) { }

	private static void LogVersion() { }

	public static void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public static void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public static void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public static void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public static void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public static void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	private static void set_AppId(string value) { }

	[CompilerGenerated]
	private static void set_ClientToken(string value) { }

	internal static void set_FacebookDomain(string value) { }

	internal static void set_FacebookImpl(IFacebook value) { }

	public static void set_GraphApiVersion(string value) { }

	public static void set_LimitAppEventUsage(bool value) { }

	[CompilerGenerated]
	private static void set_OnDLLLoadedDelegate(OnDLLLoaded value) { }

	public static void ShareLink(Uri contentURL = null, string contentTitle = "", string contentDescription = "", Uri photoURL = null, FacebookDelegate<IShareResult> callback = null) { }

	public static void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public static void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public static void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public static void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public static void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

	public static void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public static void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, string travelId, FacebookDelegate<IMediaUploadResult> callback) { }

}

