//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKit
{

	public static string BuildVersion
	{
		 get { } //Length: 32
	}

	public static SayKitConfig config
	{
		 get { } //Length: 32
	}

	public static SayKitGameConfig gameConfig
	{
		 get { } //Length: 32
	}

	public static int GetVersion
	{
		 get { } //Length: 32
	}

	public static float initializedProgress
	{
		 get { } //Length: 32
	}

	public static bool isInitialized
	{
		 get { } //Length: 32
	}

	public static bool isPremium
	{
		 get { } //Length: 32
	}

	public static RemoteConfig remoteConfig
	{
		 get { } //Length: 32
	}

	public static RuntimeInfo runtimeInfo
	{
		 get { } //Length: 32
	}

	public SayKit() { }

	public static void changeLanguage(CultureInfo cultureInfo, Action<Boolean> OnLanguageChanged = null) { }

	public static void changeLanguage(SayKitLanguage language, Action<Boolean> OnLanguageChanged = null) { }

	public static void changeLanguage(string language, Action<Boolean> OnLanguageChanged = null) { }

	public static void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public static void disablePremium() { }

	public static void DisableSayKitLogs() { }

	public static void enablePremium() { }

	public static void endFPSTag(string tagName) { }

	public static string get_BuildVersion() { }

	public static SayKitConfig get_config() { }

	public static SayKitGameConfig get_gameConfig() { }

	public static int get_GetVersion() { }

	public static float get_initializedProgress() { }

	public static bool get_isInitialized() { }

	public static bool get_isPremium() { }

	public static RemoteConfig get_remoteConfig() { }

	public static RuntimeInfo get_runtimeInfo() { }

	public static AttributionResponseData GetAttributionData() { }

	public static void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public static float GetBackgroundBannerSize() { }

	public static SayKitLanguage getCurrentLanguage() { }

	public static int GetFreeMemory() { }

	public static string GetFullCurrentLanguage() { }

	public static ValueTuple<String, CultureInfo> GetFullCurrentLanguageWithCultureInfo() { }

	public static bool GetGdprStatus() { }

	public static EInitState GetInitState() { }

	public static string getLocalizedString(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null) { }

	public static ValueTuple<String, Boolean> getLocalizedTuple(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null) { }

	public static void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public static string GetNotificationToken() { }

	public static int GetPlayingTime() { }

	public static string GetPrivacyPolicyLink() { }

	public static void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public static int GetRequestConfigTimestamp() { }

	public static string GetSessionId() { }

	public static int GetTotalMemory() { }

	public static bool hasLocalizedMessage(string key) { }

	public static void hideBanner() { }

	public static void init(SayKitConfig sayKitConfig) { }

	public static bool IsBannerEnabled() { }

	public static bool IsDebugUser() { }

	public static bool isFacebookSDKInitialized() { }

	public static Nullable<Boolean> isGdprApplicable() { }

	public static bool isInterstitialAvailable(string place, int countdown = 0) { }

	public static bool IsRateAppPopupShown() { }

	public static bool isRewardedAvailable(string place) { }

	public static bool isRewardedPlacementAvailable(string place) { }

	public static void logCrashlytics(string message) { }

	public static void logCrashlyticsException(Exception exception) { }

	public static void logFBAppEvent(string logEvent, Nullable<Single> valueToSum = null, Dictionary<String, Object> parameters = null) { }

	public static void logFirebaseEvent(string eventName, Nullable<Single> valueToSum = null, Dictionary<String, Object> parameters = null) { }

	public static void logFirebaseEvent(string eventName, string paramName, object paramValue) { }

	public static void logFirebaseEvent(string eventName, string extraParam = "") { }

	public static void OpenCustomUrl(string url) { }

	public static void OpenGooglePlaySubscriptionCenter(string productId) { }

	public static string OpenSupportPage(string extra = "") { }

	public static bool overrideSystemLanguage(SayKitLanguage language) { }

	public static bool overrideSystemLanguage(CultureInfo cultureInfo) { }

	public static bool overrideSystemLanguage(string language) { }

	public static void overrideTrackLevel(int level) { }

	public static void PurchaseProduct(SKProductInfo productInfo, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null) { }

	public static void requestConfigMigration(string sourceVersion) { }

	public static void RequestLiveServer(string requestName, string requestData, Action<String> onRequestResult) { }

	public static void RequestNotificationToken() { }

	public static void RequestPayerPrediction(Action<LiveRequestPayerPrediction> onRequestResult) { }

	public static bool RequestRemoteConfigUpdate() { }

	public static void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

	public static void revokeGdprConsent() { }

	public static void setCrashlyticsParam(string paramName, string paramValue) { }

	public static void SetExperimentDeviceId(string deviceId) { }

	public static void SetFirebaseUserId(string firebaseUserId) { }

	public static void setFirebaseUserProperty(string key, string value = "") { }

	public static void SetFPSGameContext(string data) { }

	public static void SetGameContext(string gameContext) { }

	public static void SetPlayerId(string playerId) { }

	public static void SetUnityExceptionContext(string data) { }

	public static void showBanner() { }

	public static bool showCustomRateAppPopup(int rate = 0) { }

	public static bool showInterstitial(string place, Action onCloseCallback = null) { }

	public static bool showInterstitialWithPopup(string place, int countdown, Action onShowCallback = null, Action onCloseCallback = null) { }

	public static void ShowMaxMediationDebug() { }

	public static bool showRateAppPopup() { }

	public static void showRewarded(string place, Action<Boolean> onCloseCallback) { }

	public static void startFPSTag(string tagName) { }

	public static void startTimeFPSTag(string tagName, int seconds) { }

	public static void trackApplicationLoaded() { }

	public static void trackChunkCompleted(string tag) { }

	public static void trackChunkCompleted() { }

	public static void trackChunkCompleted(Dictionary<String, Object> customData, string tag, string context) { }

	public static void trackChunkCompleted(Dictionary<String, Object> customData, string tag) { }

	public static void trackChunkCompleted(Dictionary<String, Object> customData) { }

	public static void trackChunkFailed(string tag) { }

	public static void trackChunkFailed(Dictionary<String, Object> customData) { }

	public static void trackChunkFailed(Dictionary<String, Object> customData, string tag, string context) { }

	public static void trackChunkFailed(Dictionary<String, Object> customData, string tag) { }

	public static void trackChunkFailed() { }

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<String, Object> customData, string tag) { }

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<String, Object> customData) { }

	public static void trackChunkStarted(string name, int sequenceNumber, string tag) { }

	public static void trackChunkStarted(string name, int sequenceNumber) { }

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<String, Object> customData, string tag, string context) { }

	public static void trackClick(string screen, string element) { }

	public static void trackClick(string screen, string element, string context) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, string eventExtra1, string eventExtra2) { }

	public static void trackEvent(string eventName) { }

	public static void trackEvent(string eventName, long eventParam1) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, string eventExtra1) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3, string eventExtra1) { }

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string context) { }

	public static void trackEvent(string eventName, string eventExtra1) { }

	public static void trackEvent(string eventName, string eventExtra1, string eventExtra2) { }

	public static void trackEvent(string eventName, long eventParam1, string eventExtra1, string eventExtra2) { }

	public static void trackEventWithoutInit(string eventName, string eventExtra1) { }

	public static void trackHardIncome(long amount, long total, string place, string extra, string context) { }

	public static void trackHardIncome(long amount, long total, string place) { }

	public static void trackHardIncome(long amount, long total) { }

	public static void trackHardIncome(long amount, long total, string place, string extra) { }

	public static void trackHardOutcome(long amount, long total, string place) { }

	public static void trackHardOutcome(long amount, long total, string place, string extra) { }

	public static void trackHardOutcome(long amount, long total, string place, string extra, string context) { }

	public static void trackHardOutcome(long amount, long total) { }

	public static void TrackInAppOffer(string place, string extra) { }

	public static void trackInterstitialOffer(string place, string extra = "") { }

	public static void trackItem(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData, string context) { }

	public static void trackItem(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData) { }

	public static void trackItem(string item, string context) { }

	public static void trackItem(string item) { }

	public static void trackItem(string item, int ownedItems, string customData, SourceType sourceId) { }

	public static void trackItem(string item, int ownedItems, string customData, SourceType sourceId, string context) { }

	public static void trackItemLoss(string item, int ownedItems, string customData, SourceType sourceId) { }

	public static void trackItemLoss(string item, int ownedItems, string customData, SourceType sourceId, string context) { }

	public static void trackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData) { }

	public static void trackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData, string context) { }

	public static void trackLevelCompleted(int level, long score) { }

	public static void trackLevelCompleted(string tag, int level, long score) { }

	public static void trackLevelCompleted(string tag, int level, long score, string extra1, int number, string extra2, string context) { }

	public static void trackLevelCompleted(string tag, int level, long score, string extra1, int number, string extra2) { }

	public static void trackLevelCompleted(string tag, int level, long score, string extra1) { }

	public static void trackLevelExtraCompleted(string tag, long score, int number, string extra1, string extra2, string context) { }

	public static void trackLevelExtraCompleted(string tag, long score, int number, string extra1, string extra2) { }

	public static void trackLevelExtraCompleted(long score) { }

	public static void trackLevelExtraCompleted(string tag, long score) { }

	public static void trackLevelExtraCompleted(string tag, long score, string extra1) { }

	public static void trackLevelExtraFailed(string tag, long score) { }

	public static void trackLevelExtraFailed(string tag, long score, string extra1) { }

	public static void trackLevelExtraFailed(string tag, long score, int number, string extra1, string extra2) { }

	public static void trackLevelExtraFailed(long score) { }

	public static void trackLevelExtraFailed(string tag, long score, int number, string extra1, string extra2, string context) { }

	public static void trackLevelExtraStarted(string tag, int number, string extra1, string extra2) { }

	public static void trackLevelExtraStarted(string tag, string extra1) { }

	public static void trackLevelExtraStarted(string tag, int number, string extra1, string extra2, string context) { }

	public static void trackLevelExtraStarted(string tag) { }

	public static void trackLevelExtraStarted() { }

	public static void trackLevelFailed(int level, long score) { }

	public static void trackLevelFailed(string tag, int level, long score) { }

	public static void trackLevelFailed(string tag, int level, long score, string extra1) { }

	public static void trackLevelFailed(string tag, int level, long score, string extra1, int number, string extra2) { }

	public static void trackLevelFailed(string tag, int level, long score, string extra1, int number, string extra2, string context) { }

	public static void trackLevelStageCompleted(string tag, int number, long score, string extra1, string extra2, string context) { }

	public static void trackLevelStageCompleted(string tag, int number, long score, string extra1, string extra2) { }

	public static void trackLevelStageCompleted(string tag, int number, long score) { }

	public static void trackLevelStageCompleted(int number, long score) { }

	public static void trackLevelStageFailed(int number, long score) { }

	public static void trackLevelStageFailed(string tag, int number, long score, string extra1, string extra2, string context) { }

	public static void trackLevelStageFailed(string tag, int number, long score) { }

	public static void trackLevelStageFailed(string tag, int number, long score, string extra1, string extra2) { }

	public static void trackLevelStageStarted(int number) { }

	public static void trackLevelStageStarted(string tag, int number) { }

	public static void trackLevelStageStarted(string tag, int number, string extra1, string extra2) { }

	public static void trackLevelStageStarted(string tag, int number, string extra1, string extra2, string context) { }

	public static void trackLevelStarted(int level) { }

	public static void trackLevelStarted(string tag, int level) { }

	public static void trackLevelStarted(string tag, int level, long score, string extra1, int number, string extra2, string context) { }

	public static void trackLevelStarted(string tag, int level, long score, string extra1) { }

	public static void trackLevelStarted(string tag, int level, long score, string extra1, int number, string extra2) { }

	public static void trackRewardedOffer(string place, string extra = "") { }

	public static void trackScreen(string screen, string context) { }

	public static void trackScreen(string screen) { }

	public static void trackSoftIncome(long amount, long total, string place, string extra, string context) { }

	public static void trackSoftIncome(long amount, long total, string place, string extra) { }

	public static void trackSoftIncome(long amount, long total, string place) { }

	public static void trackSoftIncome(long amount, long total) { }

	public static void trackSoftOutcome(long amount, long total, string place, string extra, string context) { }

	public static void trackSoftOutcome(long amount, long total, string place, string extra) { }

	public static void trackSoftOutcome(long amount, long total, string place) { }

	public static void trackSoftOutcome(long amount, long total) { }

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string eventExtra2) { }

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string eventExtra2, string context) { }

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, string eventExtra1, string eventExtra2) { }

	public static void trackTutorialCompleted(string context) { }

	public static void trackTutorialCompleted() { }

	public static void trackTutorialStep(string tutorialName, string stepName) { }

	public static void trackTutorialStep(string tutorialName, string stepName, string context) { }

}

