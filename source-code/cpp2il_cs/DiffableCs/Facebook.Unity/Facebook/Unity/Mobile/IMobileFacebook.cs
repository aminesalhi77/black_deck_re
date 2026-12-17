namespace Facebook.Unity.Mobile;

internal interface IMobileFacebook : IFacebook, IFacebookWindows
{

	public void ChooseGamingContext(List<String> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback) { }

	public void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback) { }

	public void GameLoadComplete(FacebookDelegate<IGameLoadCompleteResult> callback) { }

	public void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback) { }

	public void GetPayload(FacebookDelegate<IPayloadResult> callback) { }

	public void InitCloudGame(FacebookDelegate<IInitCloudGameResult> callback) { }

	public bool IsImplicitPurchaseLoggingEnabled() { }

	public void OnIAPReady(FacebookDelegate<IIAPReadyResult> callback) { }

	public void OpenAppStore(FacebookDelegate<IOpenAppStoreResult> callback) { }

	public void SetAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled) { }

	public void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback) { }

}

