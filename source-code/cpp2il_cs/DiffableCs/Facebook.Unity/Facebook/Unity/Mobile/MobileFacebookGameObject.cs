namespace Facebook.Unity.Mobile;

internal abstract class MobileFacebookGameObject : FacebookGameObject, IFacebookCallbackHandler
{

	private IMobileFacebookImplementation MobileFacebook
	{
		private get { } //Length: 108
	}

	protected MobileFacebookGameObject() { }

	private IMobileFacebookImplementation get_MobileFacebook() { }

	public override void OnCancelSubscriptionComplete(string message) { }

	public override void OnChooseGamingContextComplete(string message) { }

	public override void OnConsumePurchaseComplete(string message) { }

	public override void OnCreateGamingContextComplete(string message) { }

	public override void OnCreateTournamentComplete(string message) { }

	public override void OnFetchDeferredAppLinkComplete(string message) { }

	public override void OnFriendFinderComplete(string message) { }

	public override void OnGameLoadCompleteComplete(string message) { }

	public override void OnGetCatalogComplete(string message) { }

	public override void OnGetCurrentGamingContextComplete(string message) { }

	public override void OnGetPayloadComplete(string message) { }

	public override void OnGetPurchasesComplete(string message) { }

	public override void OnGetSubscribableCatalogComplete(string message) { }

	public override void OnGetSubscriptionsComplete(string message) { }

	public override void OnGetTournamentComplete(string message) { }

	public override void OnGetTournamentsComplete(string message) { }

	public override void OnInitCloudGameComplete(string message) { }

	public override void OnLoadInterstitialAdComplete(string message) { }

	public override void OnLoadRewardedVideoComplete(string message) { }

	public override void OnOnIAPReadyComplete(string message) { }

	public override void OnOpenAppStoreComplete(string message) { }

	public override void OnPostSessionScoreComplete(string message) { }

	public override void OnPostTournamentScoreComplete(string message) { }

	public override void OnPurchaseComplete(string message) { }

	public override void OnPurchaseSubscriptionComplete(string message) { }

	public override void OnRefreshCurrentAccessTokenComplete(string message) { }

	public override void OnScheduleAppToUserNotificationComplete(string message) { }

	public override void OnShareTournamentComplete(string message) { }

	public override void OnShowInterstitialAdComplete(string message) { }

	public override void OnShowRewardedVideoComplete(string message) { }

	public override void OnSwitchGamingContextComplete(string message) { }

	public override void OnTournamentDialogCancel(string message) { }

	public override void OnTournamentDialogError(string message) { }

	public override void OnTournamentDialogSuccess(string message) { }

	public override void OnUpdateTournamentComplete(string message) { }

	public override void OnUploadImageToMediaLibraryComplete(string message) { }

	public override void OnUploadVideoToMediaLibraryComplete(string message) { }

}

