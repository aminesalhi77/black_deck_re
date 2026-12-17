namespace Facebook.Unity.Editor;

internal class EditorFacebook : FacebookBase, IMobileFacebookImplementation, IMobileFacebook, IFacebook, IFacebookWindows, IMobileFacebookResultHandler, IFacebookResultHandler, ICanvasFacebookImplementation, ICanvasFacebookResultHandler
{
	private IEditorWrapper editorWrapper; //Field offset: 0x28
	[CompilerGenerated]
	private bool <LimitEventUsage>k__BackingField; //Field offset: 0x30

	private static IFacebookCallbackHandler EditorGameObject
	{
		private get { } //Length: 68
	}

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

	public virtual string SDKVersion
	{
		 get { } //Length: 64
	}

	public EditorFacebook(IEditorWrapper wrapper, CallbackManager callbackManager) { }

	public EditorFacebook() { }

	public virtual void ActivateApp(string appId) { }

	public virtual void AppEventsLogEvent(string logEvent, Nullable<Single> valueToSum, Dictionary<String, Object> parameters) { }

	public virtual void AppEventsLogPurchase(float logPurchase, string currency, Dictionary<String, Object> parameters) { }

	public virtual void AppRequest(string message, Nullable<OGActionType> actionType, string objectId, IEnumerable<String> to, IEnumerable<Object> filters, IEnumerable<String> excludeIds, Nullable<Int32> maxRecipients, string data, string title, FacebookDelegate<IAppRequestResult> callback) { }

	public virtual void CancelSubscription(string purchaseToken, FacebookDelegate<ICancelSubscriptionResult> callback) { }

	public override void ChooseGamingContext(List<String> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public virtual void ConsumePurchase(string purchaseToken, FacebookDelegate<IConsumePurchaseResult> callback) { }

	public override void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public virtual void CreateTournament(int initialScore, string title, string imageBase64DataUrl, string sortOrder, string scoreFormat, Dictionary<String, String> data, FacebookDelegate<ITournamentResult> callback) { }

	public virtual Profile CurrentProfile() { }

	public virtual void CurrentProfile(FacebookDelegate<IProfileResult> callback) { }

	public virtual void DeleteFriendFinderInvitation(string invitationId, FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public virtual void FeedShare(string toId, Uri link, string linkName, string linkCaption, string linkDescription, Uri picture, string mediaSource, FacebookDelegate<IShareResult> callback) { }

	public override void GameLoadComplete(FacebookDelegate<IGameLoadCompleteResult> callback) { }

	private static IFacebookCallbackHandler get_EditorGameObject() { }

	[CompilerGenerated]
	public virtual bool get_LimitEventUsage() { }

	public virtual string get_SDKName() { }

	public virtual string get_SDKVersion() { }

	public virtual void GetAppLink(FacebookDelegate<IAppLinkResult> callback) { }

	public virtual void GetCatalog(FacebookDelegate<ICatalogResult> callback) { }

	public override void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public virtual void GetFriendFinderInvitations(FacebookDelegate<IFriendFinderInvitationResult> callback) { }

	public override void GetPayload(FacebookDelegate<IPayloadResult> callback) { }

	public virtual void GetPurchases(FacebookDelegate<IPurchasesResult> callback) { }

	public virtual void GetSubscribableCatalog(FacebookDelegate<ISubscribableCatalogResult> callback) { }

	public virtual void GetSubscriptions(FacebookDelegate<ISubscriptionsResult> callback) { }

	public virtual void GetTournament(FacebookDelegate<ITournamentResult> callback) { }

	public virtual void GetUserLocale(FacebookDelegate<ILocaleResult> callback) { }

	public virtual void Init(InitDelegate onInitComplete) { }

	public override void InitCloudGame(FacebookDelegate<IInitCloudGameResult> callback) { }

	public override bool IsImplicitPurchaseLoggingEnabled() { }

	public virtual void LoadInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void LoadRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public virtual void LogInWithPublishPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void LogInWithReadPermissions(IEnumerable<String> permissions, FacebookDelegate<ILoginResult> callback) { }

	public virtual void OnAppRequestsComplete(ResultContainer resultContainer) { }

	public override void OnCancelSubscriptionComplete(ResultContainer resultContainer) { }

	public override void OnChooseGamingContextComplete(ResultContainer resultContainer) { }

	public override void OnConsumePurchaseComplete(ResultContainer resultContainer) { }

	public override void OnCreateGamingContextComplete(ResultContainer resultContainer) { }

	public override void OnCreateTournamentComplete(ResultContainer resultContainer) { }

	public override void OnFacebookAuthResponseChange(ResultContainer resultContainer) { }

	public override void OnFetchDeferredAppLinkComplete(ResultContainer resultContainer) { }

	public override void OnFriendFinderComplete(ResultContainer resultContainer) { }

	public override void OnGameLoadCompleteComplete(ResultContainer resultContainer) { }

	public virtual void OnGetAppLinkComplete(ResultContainer resultContainer) { }

	public override void OnGetCatalogComplete(ResultContainer resultContainer) { }

	public override void OnGetCurrentGamingContextComplete(ResultContainer resultContainer) { }

	public override void OnGetPayloadComplete(ResultContainer resultContainer) { }

	public override void OnGetPurchasesComplete(ResultContainer resultContainer) { }

	public override void OnGetSubscribableCatalogComplete(ResultContainer resultContainer) { }

	public override void OnGetSubscriptionsComplete(ResultContainer resultContainer) { }

	public override void OnGetTournamentComplete(ResultContainer resultContainer) { }

	public override void OnGetTournamentsComplete(ResultContainer resultContainer) { }

	public override void OnHideUnity(bool hidden) { }

	public override void OnIAPReady(FacebookDelegate<IIAPReadyResult> callback) { }

	public override void OnInitCloudGameComplete(ResultContainer resultContainer) { }

	public override void OnLoadInterstitialAdComplete(ResultContainer resultContainer) { }

	public override void OnLoadRewardedVideoComplete(ResultContainer resultContainer) { }

	public virtual void OnLoginComplete(ResultContainer resultContainer) { }

	public override void OnOnIAPReadyComplete(ResultContainer resultContainer) { }

	public override void OnOpenAppStoreComplete(ResultContainer resultContainer) { }

	public override void OnPayComplete(ResultContainer resultContainer) { }

	public override void OnPostSessionScoreComplete(ResultContainer resultContainer) { }

	public override void OnPostTournamentScoreComplete(ResultContainer resultContainer) { }

	public override void OnPurchaseComplete(ResultContainer resultContainer) { }

	public override void OnPurchaseSubscriptionComplete(ResultContainer resultContainer) { }

	public override void OnRefreshCurrentAccessTokenComplete(ResultContainer resultContainer) { }

	public override void OnScheduleAppToUserNotificationComplete(ResultContainer resultContainer) { }

	public virtual void OnShareLinkComplete(ResultContainer resultContainer) { }

	public override void OnShareTournamentComplete(ResultContainer resultContainer) { }

	public override void OnShowInterstitialAdComplete(ResultContainer resultContainer) { }

	public override void OnShowRewardedVideoComplete(ResultContainer resultContainer) { }

	public override void OnSwitchGamingContextComplete(ResultContainer resultContainer) { }

	public override void OnTournamentDialogCancel(ResultContainer resultContainer) { }

	public override void OnTournamentDialogError(ResultContainer resultContainer) { }

	public override void OnTournamentDialogSuccess(ResultContainer resultContainer) { }

	public override void OnUpdateTournamentComplete(ResultContainer resultContainer) { }

	public override void OnUploadImageToMediaLibraryComplete(ResultContainer resultContainer) { }

	public override void OnUploadVideoToMediaLibraryComplete(ResultContainer resultContainer) { }

	public override void OnUrlResponse(string message) { }

	public override void OpenAppStore(FacebookDelegate<IOpenAppStoreResult> callback) { }

	public virtual void OpenFriendFinderDialog(FacebookDelegate<IGamingServicesFriendFinderResult> callback) { }

	public virtual void PostSessionScore(int score, FacebookDelegate<ISessionScoreResult> callback) { }

	public virtual void PostTournamentScore(int score, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void Purchase(string productID, FacebookDelegate<IPurchaseResult> callback, string developerPayload = "") { }

	public virtual void PurchaseSubscription(string productID, FacebookDelegate<ISubscriptionResult> callback) { }

	public virtual void ScheduleAppToUserNotification(string title, string body, Uri media, int timeInterval, string payload, FacebookDelegate<IScheduleAppToUserNotificationResult> callback) { }

	[CompilerGenerated]
	public virtual void set_LimitEventUsage(bool value) { }

	public override void SetAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled) { }

	public virtual void ShareLink(Uri contentURL, string contentTitle, string contentDescription, Uri photoURL, FacebookDelegate<IShareResult> callback) { }

	public virtual void ShareTournament(int score, Dictionary<String, String> data, FacebookDelegate<ITournamentScoreResult> callback) { }

	public virtual void ShowInterstitialAd(string placementID, FacebookDelegate<IInterstitialAdResult> callback) { }

	public virtual void ShowRewardedVideo(string placementID, FacebookDelegate<IRewardedVideoResult> callback) { }

	public override void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

	public virtual void UploadImageToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

	public virtual void UploadVideoToMediaLibrary(string caption, Uri imageUri, bool shouldLaunchMediaDialog, FacebookDelegate<IMediaUploadResult> callback) { }

}

