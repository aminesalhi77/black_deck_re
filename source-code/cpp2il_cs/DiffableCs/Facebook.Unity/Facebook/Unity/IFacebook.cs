namespace Facebook.Unity;

internal interface IFacebook : IFacebookWindows
{

	public bool Initialized
	{
		 get { } //Length: 0
	}

	public bool LimitEventUsage
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool LoggedIn
	{
		 get { } //Length: 0
	}

	public string SDKUserAgent
	{
		 get { } //Length: 0
	}

	public void ActivateApp(string appId = null) { }

	public void API(string query, HttpMethod method, WWWForm formData, FacebookDelegate<IGraphResult> callback) { }

	public void API(string query, HttpMethod method, IDictionary<String, String> formData, FacebookDelegate<IGraphResult> callback) { }

	public void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public void ConsumePurchase(string productToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public Profile CurrentProfile() { }

	public void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public bool get_Initialized() { }

	public bool get_LimitEventUsage() { }

	public bool get_LoggedIn() { }

	public string get_SDKUserAgent() { }

	public void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public void LogInWithPublishPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public void LogInWithReadPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public void LogOut() { }

	public void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public void PurchaseSubscription(string productToken, FacebookDelegate<ISubscriptionResult> callback) { }

	public void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	public void set_LimitEventUsage(bool value) { }

	public void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public void UploadVideoToMediaLibrary(string caption, Uri videoUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}

