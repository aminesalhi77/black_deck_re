namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitBridgeAndroid
{
	[Nullable(0)]
	private class Callback : AndroidJavaProxy
	{
		private readonly ISayKitBridgeCallbacks listener; //Field offset: 0x20

		internal Callback(ISayKitBridgeCallbacks listener) { }

		private void onAdDisplayed(string type, string adInfo) { }

		private void onAdRevenuePaid(string type, string adRevenueInfo) { }

		private void onAdShown(string type, string time, string network, string creativeId) { }

		private void onDeepLinkReceived(string data) { }

		private void onInAppProductChecked(string json) { }

		private void onInitStateChanged(int number, float progress) { }

		private void onInterstitialClosed() { }

		private void onLocalizationsUpdated(string data) { }

		private void onNonConfirmedPurchaseReceived() { }

		private void onNotificationTokenReceived(string token) { }

		private void onOfferwallRewardReceived(string json) { }

		private void onRemoteConfigUpdated(string path) { }

		private void onRewardedClosed(bool rewarded) { }

		private void onSayCatalogueShown(string placement) { }

		private void onSupportResult(bool result) { }

	}

	[Nullable(0)]
	private class SayKitBridgeNonConfirmProductsCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			[Nullable(0)]
			public string json; //Field offset: 0x10
			[Nullable(0)]
			public SayKitBridgeNonConfirmProductsCallback <>4__this; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <invoke>b__0() { }

			internal void <invoke>b__1(Exception e) { }

		}

		[CompilerGenerated]
		private Action<SKPurchasedProduct[], SKBillingError> <OnNonConfirmedProductsFetched>k__BackingField; //Field offset: 0x20

		public Action<SKPurchasedProduct[], SKBillingError> OnNonConfirmedProductsFetched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SayKitBridgeNonConfirmProductsCallback() { }

		[CompilerGenerated]
		public Action<SKPurchasedProduct[], SKBillingError> get_OnNonConfirmedProductsFetched() { }

		public void invoke(string json) { }

		[CompilerGenerated]
		public void set_OnNonConfirmedProductsFetched(Action<SKPurchasedProduct[], SKBillingError> value) { }

	}

	[Nullable(0)]
	private class SayKitBridgeProductFetchCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			[Nullable(0)]
			public string json; //Field offset: 0x10
			[Nullable(0)]
			public SayKitBridgeProductFetchCallback <>4__this; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <invoke>b__0() { }

			internal void <invoke>b__1(Exception e) { }

		}

		[CompilerGenerated]
		private Action<SKProduct[], SKBillingError> <OnProductsFetch>k__BackingField; //Field offset: 0x20

		public Action<SKProduct[], SKBillingError> OnProductsFetch
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SayKitBridgeProductFetchCallback() { }

		[CompilerGenerated]
		public Action<SKProduct[], SKBillingError> get_OnProductsFetch() { }

		public void invoke(string json) { }

		[CompilerGenerated]
		public void set_OnProductsFetch(Action<SKProduct[], SKBillingError> value) { }

	}

	[Nullable(0)]
	private class SayKitBridgePurchasedProductsCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			[Nullable(0)]
			public string json; //Field offset: 0x10
			[Nullable(0)]
			public SayKitBridgePurchasedProductsCallback <>4__this; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <invoke>b__0() { }

			internal void <invoke>b__1(Exception e) { }

		}

		[CompilerGenerated]
		private Action<String[], SKInAppSubscription[], SKBillingError> <OnPurchasedProductsResponse>k__BackingField; //Field offset: 0x20

		public Action<String[], SKInAppSubscription[], SKBillingError> OnPurchasedProductsResponse
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SayKitBridgePurchasedProductsCallback() { }

		[CompilerGenerated]
		public Action<String[], SKInAppSubscription[], SKBillingError> get_OnPurchasedProductsResponse() { }

		public void invoke(string json) { }

		[CompilerGenerated]
		public void set_OnPurchasedProductsResponse(Action<String[], SKInAppSubscription[], SKBillingError> value) { }

	}

	[Nullable(0)]
	private class SayKitBridgePurchasingProductCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			[Nullable(0)]
			public string json; //Field offset: 0x10
			[Nullable(0)]
			public SayKitBridgePurchasingProductCallback <>4__this; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <invoke>b__0() { }

			internal void <invoke>b__1(Exception e) { }

		}

		[CompilerGenerated]
		private Action<Boolean, SKPurchasedProduct, SKBillingError> <OnPurchaseProductCompleted>k__BackingField; //Field offset: 0x20

		public Action<Boolean, SKPurchasedProduct, SKBillingError> OnPurchaseProductCompleted
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SayKitBridgePurchasingProductCallback() { }

		[CompilerGenerated]
		public Action<Boolean, SKPurchasedProduct, SKBillingError> get_OnPurchaseProductCompleted() { }

		public void invoke(string json) { }

		[CompilerGenerated]
		public void set_OnPurchaseProductCompleted(Action<Boolean, SKPurchasedProduct, SKBillingError> value) { }

	}

	[Nullable(0)]
	private class SayKitBridgeRequestLiveServerCallback : AndroidJavaProxy
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			[Nullable(0)]
			public SayKitBridgeRequestLiveServerCallback <>4__this; //Field offset: 0x10
			[Nullable(0)]
			public string json; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal void <invoke>b__0() { }

		}

		[CompilerGenerated]
		private Action<String> <OnRequestResult>k__BackingField; //Field offset: 0x20

		public Action<String> OnRequestResult
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public SayKitBridgeRequestLiveServerCallback() { }

		[CompilerGenerated]
		public Action<String> get_OnRequestResult() { }

		public void invoke(string json) { }

		[CompilerGenerated]
		public void set_OnRequestResult(Action<String> value) { }

	}

	private static readonly AndroidJavaClass sayKitUnityBridgeJava; //Field offset: 0x0

	private static SayKitBridgeAndroid() { }

	public SayKitBridgeAndroid() { }

	public void ChangeLanguage(int language) { }

	public void CheckInAppProduct(string json) { }

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<Boolean, SKBillingError> onConfirmProductCompleted) { }

	public void DisableLogs() { }

	public void DisablePremium() { }

	public void EnablePremium() { }

	public string GetAdvertisingId() { }

	public string GetAppVersion() { }

	public int GetAppVersionCode() { }

	public string GetAppVersionFullName() { }

	public string GetAppVersionOriginalName() { }

	public AttributionResponseData GetAttributionData() { }

	public string GetATTStatus() { }

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched) { }

	public float GetBackgroundBannerSize() { }

	public SayKitLanguage GetCurrentLanguage() { }

	public string GetDeviceId() { }

	public string GetDeviceModel() { }

	public string GetDeviceOs() { }

	public int GetFreeMemory() { }

	public string GetFullCurrentLanguage() { }

	public ValueTuple<String, CultureInfo> GetFullCurrentLanguageWithCultureInfo() { }

	public bool GetGdprStatus() { }

	public int GetInitStateNumber() { }

	public float GetInitStateProgress() { }

	public string GetLanguage() { }

	public string GetLocalizedString(string key, string val1, string val2, string val3, string val4, string val5) { }

	public string GetLocalizedTuple(string key, string val1, string val2, string val3, string val4, string val5) { }

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched) { }

	public string GetNotificationToken() { }

	public int GetPlayingTime() { }

	public string GetPrivacyPolicyLink() { }

	public void GetPurchasedProducts(Action<String[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched) { }

	public bool GetRateAppShown() { }

	public int GetRequestConfigTimestamp() { }

	public string GetRuntimeInfo() { }

	public int GetSdkVersionCode() { }

	public string GetSdkVersionName() { }

	public string GetSessionId() { }

	public int GetSubscriptionExpirationTimestamp() { }

	public string GetSystemProxy() { }

	public string GetThermalState() { }

	public int GetTotalMemory() { }

	public bool HasLocalizedMessage(string key) { }

	public void HideBanner() { }

	public void InitIfNeeded(string configJson, string environmentParams) { }

	public bool IsAppInstalled(string packageName) { }

	public bool IsAppStoreAvailable() { }

	public bool IsFacebookSdkInitialized() { }

	public bool IsGdprApplicable() { }

	public bool IsInitialized() { }

	public bool IsInterstitialAvailable(string place, int countdown) { }

	public bool IsPremium() { }

	public bool IsRewardedAvailable(string place) { }

	public bool IsRewardedPlacementAvailable(string place) { }

	public void LogCrashlytics(string message) { }

	public void LogCrashlyticsException(Exception exception) { }

	public void LogFacebookEvent(string name, float valueToSum, string paramsJson) { }

	public void LogFirebaseEvent(string name, float valueToSum, string paramsJson) { }

	public void OpenCustomUrl(string url) { }

	public void OpenGooglePlaySubscriptionCenter(string productId) { }

	public void OpenStoreProductView(int storeId, string skadData, string storeUrl) { }

	public string OpenSupportPage(string extra) { }

	public bool OverrideSystemLanguage(string language) { }

	public void OverrideTrackLevel(int level) { }

	public string PrioritizedLanguages() { }

	public void PurchaseProduct(SKProductInfo productInfo, string offer, string placement, Action<Boolean, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null) { }

	public void RequestConfigMigration(string sourceVersion) { }

	public void RequestLiveServer(string requestName, string requestData, Action<String> onRequestResult) { }

	public void RequestNotificationToken() { }

	public bool RequestRemoteConfigUpdate() { }

	public void RestorePurchases(Action<String[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted) { }

	public void RevokeGdprConsent() { }

	public void SetCallbacks(ISayKitBridgeCallbacks listener) { }

	public void SetCrashlyticsParam(string key, string value) { }

	public void SetExperimentDeviceId(string deviceId) { }

	public void SetFirebaseUserId(string firebaseUserId) { }

	public void SetFirebaseUserProperty(string key, string value) { }

	public void SetGameContext(string gameContext) { }

	public void SetPlayerId(string playerId) { }

	public void ShowBanner() { }

	public bool ShowCustomRateAppPopup(int rate) { }

	public bool ShowInterstitial(string place, int countdown) { }

	public void ShowMaxMediationDebug() { }

	public bool ShowRateAppPopup() { }

	public bool ShowRewarded(string place) { }

	public void ShowSayCatalogue(string placement, string catalogParams = "") { }

	public void TrackApplicationLoaded() { }

	public void TrackAvailableMemory() { }

	public void TrackChunkCompleted(string paramsJson, string tag, string context = null) { }

	public void TrackChunkFailed(string paramsJson, string tag, string context = null) { }

	public void TrackChunkStarted(string name, int number, string paramsJson, string tag, string context = null) { }

	public void TrackClick(string screen, string element, string context = null) { }

	public void TrackEvent(string name, long param1 = 0, long param2 = 0, long param3 = 0, long param4 = 0, string extra1 = "", string extra2 = "", string tag = "", string context = null) { }

	public void TrackHardIncome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackHardOutcome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackInAppOffer(string place, string extra) { }

	public void TrackInterstitialOffer(string place, string extra) { }

	public void TrackItem(string name, int ownedItems, int sourceType, string paramsJson, string context = null) { }

	public void TrackItemLoss(string name, int ownedItems, int sourceType, string paramsJson, string context = null) { }

	public void TrackLevelCompleted(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraCompleted(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraFailed(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelExtraStarted(int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelFailed(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageCompleted(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageFailed(long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStageStarted(int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackLevelStarted(int level, long score, int number, string extra1, string extra2, string tag, string context = null) { }

	public void TrackRewardedOffer(string place, string extra) { }

	public void TrackSayCatalogueOffer(string sourceType) { }

	public void TrackScreen(string screen, string context = null) { }

	public void TrackSoftIncome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackSoftOutcome(long amount, long total, string place, string extra, string context = null) { }

	public void TrackTutorialCompleted(string context = null) { }

	public void TrackTutorialStep(string name, string step, string context = null) { }

}

