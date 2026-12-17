namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass131_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public SKProductInfo[] productInfos; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<SKProduct[], SKBillingError> onAvailableProductsFetched; //Field offset: 0x18

		public <>c__DisplayClass131_0() { }

		internal void <GetAvailableProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass132_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched; //Field offset: 0x10

		public <>c__DisplayClass132_0() { }

		internal void <GetNonConfirmedProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass133_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		public Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched; //Field offset: 0x10

		public <>c__DisplayClass133_0() { }

		internal void <GetPurchasedProducts>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass134_0
	{
		[Nullable(0)]
		public SKProductInfo productInfo; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted; //Field offset: 0x18
		[Nullable(0)]
		public string offer; //Field offset: 0x20
		[Nullable(0)]
		public string placement; //Field offset: 0x28
		[Nullable(0)]
		public SKPurchaseOptions options; //Field offset: 0x30

		public <>c__DisplayClass134_0() { }

		internal void <PurchaseProduct>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass135_0
	{
		[Nullable(0)]
		public SKPurchasedProduct purchasedProduct; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Boolean, SKBillingError> onConfirmProductCompleted; //Field offset: 0x18

		public <>c__DisplayClass135_0() { }

		internal void <ConfirmPurchase>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass136_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		public Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted; //Field offset: 0x10

		public <>c__DisplayClass136_0() { }

		internal void <RestorePurchases>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		[Nullable(0)]
		public string extra; //Field offset: 0x18

		public <>c__DisplayClass42_0() { }

		internal void <TrackInterstitialOffer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		[Nullable(0)]
		public string place; //Field offset: 0x10
		[Nullable(0)]
		public string extra; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <TrackRewardedOffer>b__0() { }

	}

	private static SKManager _instance; //Field offset: 0x0
	public int Version; //Field offset: 0x10
	public int InitCount; //Field offset: 0x14
	private EInitState _initState; //Field offset: 0x18
	[CompilerGenerated]
	private SayKitConfig <Config>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <InitializedProgress>k__BackingField; //Field offset: 0x28

	public string BuildVersion
	{
		 get { } //Length: 148
	}

	public private SayKitConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SayKitGameConfig GameConfig
	{
		 get { } //Length: 96
	}

	public EInitState GetInitState
	{
		 get { } //Length: 8
	}

	public private float InitializedProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static SKManager Instance
	{
		 get { } //Length: 132
	}

	public bool IsInitialized
	{
		 get { } //Length: 16
	}

	public bool IsPremium
	{
		 get { } //Length: 148
	}

	public RemoteConfig RemoteConfig
	{
		 get { } //Length: 148
	}

	public RuntimeInfo RuntimeInfo
	{
		 get { } //Length: 460
	}

	public SKManager() { }

	public void ChangeLanguage(CultureInfo cultureInfo, Action<Boolean> OnLanguageChanged = null) { }

	public void ChangeLanguage(SayKitLanguage language, Action<Boolean> OnLanguageChanged = null) { }

	public void ChangeLanguage(string language, Action<Boolean> OnLanguageChanged = null) { }

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public void DisablePremium() { }

	public void DisableSayKitLogs() { }

	public void EnablePremium() { }

	public void EndFPSTag(string tagName) { }

	public string get_BuildVersion() { }

	[CompilerGenerated]
	public SayKitConfig get_Config() { }

	public SayKitGameConfig get_GameConfig() { }

	public EInitState get_GetInitState() { }

	[CompilerGenerated]
	public float get_InitializedProgress() { }

	public static SKManager get_Instance() { }

	public bool get_IsInitialized() { }

	public bool get_IsPremium() { }

	public RemoteConfig get_RemoteConfig() { }

	public RuntimeInfo get_RuntimeInfo() { }

	public AttributionResponseData GetAttributionData() { }

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public float GetBackgroundBannerSize() { }

	public SayKitLanguage GetCurrentSayKitLanguage() { }

	public int GetFreeMemory() { }

	public string GetFullCurrentLanguage() { }

	public ValueTuple<String, CultureInfo> GetFullCurrentLanguageWithCultureInfo() { }

	public bool GetGdprStatus() { }

	public string GetLocalizedString(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null) { }

	public ValueTuple<String, Boolean> GetLocalizedTuple(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null) { }

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public string GetNotificationToken() { }

	public int GetPlayingTime() { }

	public string GetPrivacyPolicyLink() { }

	public void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public int GetRequestConfigTimestamp() { }

	public string GetSessionId() { }

	public int GetTotalMemory() { }

	public bool HasLocalizedMessage(string key) { }

	public void HideBanner(bool isExternalCall = false) { }

	public void Initialize(SayKitConfig sayKitConfig) { }

	public bool IsBannerEnabled() { }

	public bool IsDebugUser() { }

	public bool IsFacebookSDKInitialized() { }

	public bool IsGdprApplicable() { }

	public bool IsInterstitialAvailable(string place, int countdown = 0) { }

	public bool IsRateAppPopupShown() { }

	public bool IsRewardedAvailable(string place) { }

	public bool IsRewardedPlacementAvailable(string place) { }

	public void LogCrashlytics(string message) { }

	public void LogCrashlyticsException(Exception exception) { }

	public void LogFacebookEvent(string logEvent, float valueToSum, Dictionary<String, Object> parameters = null) { }

	public void LogFirebaseEvent(string eventName, string paramName, object paramValue) { }

	public void LogFirebaseEvent(string eventName, float valueToSum, Dictionary<String, Object> parameters = null) { }

	public void LogFirebaseEvent(string eventName, string extraParam = "") { }

	private void OnSayKitInitialized() { }

	public void OpenCustomUrl(string url) { }

	public void OpenGooglePlaySubscriptionCenter(string productId) { }

	public string OpenSupportPage(string extra) { }

	public bool OverrideSystemLanguage(string language) { }

	public bool OverrideSystemLanguage(SayKitLanguage language) { }

	public bool OverrideSystemLanguage(CultureInfo cultureInfo) { }

	public void OverrideTrackLevel(int level) { }

	public void PurchaseProduct(SKProductInfo productInfo, string offer, string placement, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null) { }

	public void RequestConfigMigration(string sourceVersion) { }

	public void RequestLiveServer(string requestName, string requestData, Action<String> onRequestResult) { }

	public void RequestNotificationToken() { }

	public void RequestPayerPrediction(Action<LiveRequestPayerPrediction> onRequestResult) { }

	public bool RequestRemoteConfigUpdate() { }

	public void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

	public void RevokeGdprConsent() { }

	[CompilerGenerated]
	private void set_Config(SayKitConfig value) { }

	[CompilerGenerated]
	private void set_InitializedProgress(float value) { }

	public void SetCrashlyticsParam(string paramName, string paramValue) { }

	public void SetExperimentDeviceId(string deviceId) { }

	public void SetFirebaseUserId(string firebaseUserId) { }

	public void SetFirebaseUserProperty(string key, string value = "") { }

	public void SetFPSGameContext(string data) { }

	public void SetGameContext(string gameContext) { }

	public void SetPlayerId(string playerId) { }

	public void SetUnityExceptionContext(string data) { }

	public void ShowBanner(bool isExternalCall = false) { }

	public bool ShowCustomRateAppPopup(int rate) { }

	public bool ShowInterstitial(string place, Action onCloseCallback = null) { }

	public bool ShowInterstitialWithPopup(string place, int countdown, Action onShowCallback = null, Action onCloseCallback = null) { }

	public void ShowMaxMediationDebug() { }

	public bool ShowRateAppPopup() { }

	public void ShowRewarded(string place, Action<Boolean> onCloseCallback) { }

	public void StartFPSTag(string tagName) { }

	public void StartTimeFPSTag(string tagName, int seconds) { }

	public void TrackApplicationLoaded() { }

	public void TrackChunkCompleted(Dictionary<String, Object> customData = null, string tag = "", string context = null) { }

	public void TrackChunkFailed(Dictionary<String, Object> customData = null, string tag = "", string context = null) { }

	public void TrackChunkStarted(string name, int sequenceNumber, Dictionary<String, Object> customData = null, string tag = "", string context = null) { }

	public void TrackClick(string screen, string element, string context = null) { }

	public void TrackEvent(string eventName = "", string tag = "", long param1 = 0, long param2 = 0, long param3 = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackEventWithoutInit(string name, string extra1) { }

	public void TrackHardIncome(long amount, long total, string place = "", string extra = "", string context = null) { }

	public void TrackHardOutcome(long amount, long total, string place = "", string extra = "", string context = null) { }

	public void TrackInAppOffer(string place, string extra) { }

	public void TrackInterstitialOffer(string place, string extra) { }

	public void TrackItem(string item, string context = null) { }

	public void TrackItem(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData, string context = null) { }

	public void TrackItem(string item, int ownedItems, string customData, SourceType sourceId, string context = null) { }

	public void TrackItemLoss(string item, int ownedItems, string customData, SourceType sourceId, string context = null) { }

	public void TrackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<String, Object> customData, string context = null) { }

	public void TrackLevelCompleted(string tag = "", int level = 0, long score = 0, string extra1 = "", int number = 0, string extra2 = "", string context = null) { }

	public void TrackLevelExtraCompleted(string tag = "", long score = 0, int number = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelExtraFailed(string tag = "", long score = 0, int number = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelExtraStarted(string tag = "", int number = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelFailed(string tag = "", int level = 0, long score = 0, string extra1 = "", int number = 0, string extra2 = "", string context = null) { }

	public void TrackLevelStageCompleted(string tag = "", int number = 0, long score = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelStageFailed(string tag = "", int number = 0, long score = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelStageStarted(string tag = "", int number = 0, string extra1 = "", string extra2 = "", string context = null) { }

	public void TrackLevelStarted(string tag = "", int level = 0, long score = 0, string extra1 = "", int number = 0, string extra2 = "", string context = null) { }

	public void TrackRewardedOffer(string place, string extra) { }

	public void TrackScreen(string screen, string context = null) { }

	public void TrackSoftIncome(long amount, long total, string place = "", string extra = "", string context = null) { }

	public void TrackSoftOutcome(long amount, long total, string place = "", string extra = "", string context = null) { }

	public void TrackTutorialCompleted() { }

	public void TrackTutorialCompleted(string context) { }

	public void TrackTutorialStep(string tutorialName, string stepName, string context = null) { }

	internal void UpdateInitState(int number, float progress) { }

}

