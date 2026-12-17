using System.Collections.Generic;

namespace Facebook.Unity.Mobile;

internal interface IMobileFacebook : IFacebook, IFacebookWindows
{
	bool IsImplicitPurchaseLoggingEnabled();

	void SetAutoLogAppEventsEnabled(bool autoLogAppEventsEnabled);

	void OnIAPReady(FacebookDelegate<IIAPReadyResult> callback);

	void InitCloudGame(FacebookDelegate<IInitCloudGameResult> callback);

	void GameLoadComplete(FacebookDelegate<IGameLoadCompleteResult> callback);

	void GetPayload(FacebookDelegate<IPayloadResult> callback);

	void OpenAppStore(FacebookDelegate<IOpenAppStoreResult> callback);

	void CreateGamingContext(string playerID, FacebookDelegate<ICreateGamingContextResult> callback);

	void SwitchGamingContext(string gamingContextID, FacebookDelegate<ISwitchGamingContextResult> callback);

	void ChooseGamingContext(List<string> filters, int minSize, int maxSize, FacebookDelegate<IChooseGamingContextResult> callback);

	void GetCurrentGamingContext(FacebookDelegate<IGetCurrentGamingContextResult> callback);
}
