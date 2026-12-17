namespace Facebook.Unity.Mobile;

internal interface IMobileFacebookResultHandler : IFacebookResultHandler
{

	public void OnCancelSubscriptionComplete(ResultContainer resultContainer) { }

	public void OnChooseGamingContextComplete(ResultContainer resultContainer) { }

	public void OnConsumePurchaseComplete(ResultContainer resultContainer) { }

	public void OnCreateGamingContextComplete(ResultContainer resultContainer) { }

	public void OnCreateTournamentComplete(ResultContainer resultContainer) { }

	public void OnFetchDeferredAppLinkComplete(ResultContainer resultContainer) { }

	public void OnFriendFinderComplete(ResultContainer resultContainer) { }

	public void OnGameLoadCompleteComplete(ResultContainer resultContainer) { }

	public void OnGetCatalogComplete(ResultContainer resultContainer) { }

	public void OnGetCurrentGamingContextComplete(ResultContainer resultContainer) { }

	public void OnGetPayloadComplete(ResultContainer resultContainer) { }

	public void OnGetPurchasesComplete(ResultContainer resultContainer) { }

	public void OnGetSubscribableCatalogComplete(ResultContainer resultContainer) { }

	public void OnGetSubscriptionsComplete(ResultContainer resultContainer) { }

	public void OnGetTournamentComplete(ResultContainer resultContainer) { }

	public void OnGetTournamentsComplete(ResultContainer resultContainer) { }

	public void OnInitCloudGameComplete(ResultContainer resultContainer) { }

	public void OnLoadInterstitialAdComplete(ResultContainer resultContainer) { }

	public void OnLoadRewardedVideoComplete(ResultContainer resultContainer) { }

	public void OnOnIAPReadyComplete(ResultContainer resultContainer) { }

	public void OnOpenAppStoreComplete(ResultContainer resultContainer) { }

	public void OnPostSessionScoreComplete(ResultContainer resultContainer) { }

	public void OnPostTournamentScoreComplete(ResultContainer resultContainer) { }

	public void OnPurchaseComplete(ResultContainer resultContainer) { }

	public void OnPurchaseSubscriptionComplete(ResultContainer resultContainer) { }

	public void OnRefreshCurrentAccessTokenComplete(ResultContainer resultContainer) { }

	public void OnScheduleAppToUserNotificationComplete(ResultContainer resultContainer) { }

	public void OnShareTournamentComplete(ResultContainer resultContainer) { }

	public void OnShowInterstitialAdComplete(ResultContainer resultContainer) { }

	public void OnShowRewardedVideoComplete(ResultContainer resultContainer) { }

	public void OnSwitchGamingContextComplete(ResultContainer resultContainer) { }

	public void OnTournamentDialogCancel(ResultContainer resultContainer) { }

	public void OnTournamentDialogError(ResultContainer resultContainer) { }

	public void OnTournamentDialogSuccess(ResultContainer resultContainer) { }

	public void OnUpdateTournamentComplete(ResultContainer resultContainer) { }

	public void OnUploadImageToMediaLibraryComplete(ResultContainer resultContainer) { }

	public void OnUploadVideoToMediaLibraryComplete(ResultContainer resultContainer) { }

}

