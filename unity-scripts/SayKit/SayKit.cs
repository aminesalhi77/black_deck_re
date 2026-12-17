using System;
using System.Collections.Generic;
using System.Globalization;
using SayKitInternal;

public class SayKit
{
	public static int GetVersion => 0;

	public static string BuildVersion => null;

	public static SayKitConfig config => null;

	public static RuntimeInfo runtimeInfo => null;

	public static RemoteConfig remoteConfig => null;

	public static SayKitGameConfig gameConfig => null;

	public static bool isInitialized => false;

	public static float initializedProgress => 0f;

	public static bool isPremium => false;

	public static EInitState GetInitState()
	{
		return EInitState.None;
	}

	public static void init(SayKitConfig sayKitConfig)
	{
	}

	public static void showBanner()
	{
	}

	public static void hideBanner()
	{
	}

	public static float GetBackgroundBannerSize()
	{
		return 0f;
	}

	public static bool isInterstitialAvailable(string place, int countdown = 0)
	{
		return false;
	}

	public static bool isRewardedAvailable(string place)
	{
		return false;
	}

	public static bool isRewardedPlacementAvailable(string place)
	{
		return false;
	}

	public static bool showInterstitial(string place, Action onCloseCallback = null)
	{
		return false;
	}

	public static bool showInterstitialWithPopup(string place, int countdown, Action onShowCallback = null, Action onCloseCallback = null)
	{
		return false;
	}

	public static void showRewarded(string place, Action<bool> onCloseCallback)
	{
	}

	public static void trackInterstitialOffer(string place, string extra = "")
	{
	}

	public static void trackRewardedOffer(string place, string extra = "")
	{
	}

	public static string OpenSupportPage(string extra = "")
	{
		return null;
	}

	public static string GetPrivacyPolicyLink()
	{
		return null;
	}

	public static bool isFacebookSDKInitialized()
	{
		return false;
	}

	public static void logFBAppEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
	{
	}

	public static void logFirebaseEvent(string eventName, string extraParam = "")
	{
	}

	public static void logFirebaseEvent(string eventName, string paramName, object paramValue)
	{
	}

	public static void logFirebaseEvent(string eventName, float? valueToSum = null, Dictionary<string, object> parameters = null)
	{
	}

	public static void setCrashlyticsParam(string paramName, string paramValue)
	{
	}

	public static void logCrashlyticsException(Exception exception)
	{
	}

	public static void logCrashlytics(string message)
	{
	}

	public static void setFirebaseUserProperty(string key, string value = "")
	{
	}

	public static void trackLevelStarted(int level)
	{
	}

	public static void trackLevelStarted(string tag, int level)
	{
	}

	public static void trackLevelStarted(string tag, int level, long score, string extra1)
	{
	}

	public static void trackLevelStarted(string tag, int level, long score, string extra1, int number, string extra2)
	{
	}

	public static void trackLevelStarted(string tag, int level, long score, string extra1, int number, string extra2, string context)
	{
	}

	public static void trackLevelCompleted(int level, long score)
	{
	}

	public static void trackLevelCompleted(string tag, int level, long score)
	{
	}

	public static void trackLevelCompleted(string tag, int level, long score, string extra1)
	{
	}

	public static void trackLevelCompleted(string tag, int level, long score, string extra1, int number, string extra2)
	{
	}

	public static void trackLevelCompleted(string tag, int level, long score, string extra1, int number, string extra2, string context)
	{
	}

	public static void trackLevelFailed(int level, long score)
	{
	}

	public static void trackLevelFailed(string tag, int level, long score)
	{
	}

	public static void trackLevelFailed(string tag, int level, long score, string extra1)
	{
	}

	public static void trackLevelFailed(string tag, int level, long score, string extra1, int number, string extra2)
	{
	}

	public static void trackLevelFailed(string tag, int level, long score, string extra1, int number, string extra2, string context)
	{
	}

	public static void trackLevelExtraStarted()
	{
	}

	public static void trackLevelExtraStarted(string tag)
	{
	}

	public static void trackLevelExtraStarted(string tag, string extra1)
	{
	}

	public static void trackLevelExtraStarted(string tag, int number, string extra1, string extra2)
	{
	}

	public static void trackLevelExtraStarted(string tag, int number, string extra1, string extra2, string context)
	{
	}

	public static void trackLevelExtraCompleted(long score)
	{
	}

	public static void trackLevelExtraCompleted(string tag, long score)
	{
	}

	public static void trackLevelExtraCompleted(string tag, long score, string extra1)
	{
	}

	public static void trackLevelExtraCompleted(string tag, long score, int number, string extra1, string extra2)
	{
	}

	public static void trackLevelExtraCompleted(string tag, long score, int number, string extra1, string extra2, string context)
	{
	}

	public static void trackLevelExtraFailed(long score)
	{
	}

	public static void trackLevelExtraFailed(string tag, long score)
	{
	}

	public static void trackLevelExtraFailed(string tag, long score, string extra1)
	{
	}

	public static void trackLevelExtraFailed(string tag, long score, int number, string extra1, string extra2)
	{
	}

	public static void trackLevelExtraFailed(string tag, long score, int number, string extra1, string extra2, string context)
	{
	}

	public static void trackLevelStageStarted(int number)
	{
	}

	public static void trackLevelStageStarted(string tag, int number)
	{
	}

	public static void trackLevelStageStarted(string tag, int number, string extra1, string extra2)
	{
	}

	public static void trackLevelStageStarted(string tag, int number, string extra1, string extra2, string context)
	{
	}

	public static void trackLevelStageCompleted(int number, long score)
	{
	}

	public static void trackLevelStageCompleted(string tag, int number, long score)
	{
	}

	public static void trackLevelStageCompleted(string tag, int number, long score, string extra1, string extra2)
	{
	}

	public static void trackLevelStageCompleted(string tag, int number, long score, string extra1, string extra2, string context)
	{
	}

	public static void trackLevelStageFailed(int number, long score)
	{
	}

	public static void trackLevelStageFailed(string tag, int number, long score)
	{
	}

	public static void trackLevelStageFailed(string tag, int number, long score, string extra1, string extra2)
	{
	}

	public static void trackLevelStageFailed(string tag, int number, long score, string extra1, string extra2, string context)
	{
	}

	public static void trackChunkStarted(string name, int sequenceNumber)
	{
	}

	public static void trackChunkStarted(string name, int sequenceNumber, string tag)
	{
	}

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<string, object> customData)
	{
	}

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<string, object> customData, string tag)
	{
	}

	public static void trackChunkStarted(string name, int sequenceNumber, Dictionary<string, object> customData, string tag, string context)
	{
	}

	public static void trackChunkCompleted()
	{
	}

	public static void trackChunkCompleted(string tag)
	{
	}

	public static void trackChunkCompleted(Dictionary<string, object> customData)
	{
	}

	public static void trackChunkCompleted(Dictionary<string, object> customData, string tag)
	{
	}

	public static void trackChunkCompleted(Dictionary<string, object> customData, string tag, string context)
	{
	}

	public static void trackChunkFailed()
	{
	}

	public static void trackChunkFailed(string tag)
	{
	}

	public static void trackChunkFailed(Dictionary<string, object> customData)
	{
	}

	public static void trackChunkFailed(Dictionary<string, object> customData, string tag)
	{
	}

	public static void trackChunkFailed(Dictionary<string, object> customData, string tag, string context)
	{
	}

	public static void trackTutorialCompleted()
	{
	}

	public static void trackTutorialCompleted(string context)
	{
	}

	public static void trackTutorialStep(string tutorialName, string stepName)
	{
	}

	public static void trackTutorialStep(string tutorialName, string stepName, string context)
	{
	}

	public static void trackEvent(string eventName)
	{
	}

	public static void trackEvent(string eventName, long eventParam1)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, string eventExtra1)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3, string eventExtra1)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string context)
	{
	}

	public static void trackEvent(string eventName, string eventExtra1)
	{
	}

	public static void trackEvent(string eventName, string eventExtra1, string eventExtra2)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, string eventExtra1, string eventExtra2)
	{
	}

	public static void trackEvent(string eventName, long eventParam1, long eventParam2, string eventExtra1, string eventExtra2)
	{
	}

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, string eventExtra1, string eventExtra2)
	{
	}

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string eventExtra2)
	{
	}

	public static void trackTagEvent(string eventName, string tag, long eventParam1, long eventParam2, long eventParam3, string eventExtra1, string eventExtra2, string context)
	{
	}

	public static void trackItem(string item)
	{
	}

	public static void trackItem(string item, string context)
	{
	}

	public static void trackItem(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData)
	{
	}

	public static void trackItem(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData, string context)
	{
	}

	public static void trackItem(string item, int ownedItems, string customData, SourceType sourceId)
	{
	}

	public static void trackItem(string item, int ownedItems, string customData, SourceType sourceId, string context)
	{
	}

	public static void trackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData)
	{
	}

	public static void trackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData, string context)
	{
	}

	public static void trackItemLoss(string item, int ownedItems, string customData, SourceType sourceId)
	{
	}

	public static void trackItemLoss(string item, int ownedItems, string customData, SourceType sourceId, string context)
	{
	}

	public static void trackScreen(string screen)
	{
	}

	public static void trackScreen(string screen, string context)
	{
	}

	public static void trackClick(string screen, string element)
	{
	}

	public static void trackClick(string screen, string element, string context)
	{
	}

	public static void trackSoftIncome(long amount, long total)
	{
	}

	public static void trackSoftIncome(long amount, long total, string place)
	{
	}

	public static void trackSoftIncome(long amount, long total, string place, string extra)
	{
	}

	public static void trackSoftIncome(long amount, long total, string place, string extra, string context)
	{
	}

	public static void trackSoftOutcome(long amount, long total)
	{
	}

	public static void trackSoftOutcome(long amount, long total, string place)
	{
	}

	public static void trackSoftOutcome(long amount, long total, string place, string extra)
	{
	}

	public static void trackSoftOutcome(long amount, long total, string place, string extra, string context)
	{
	}

	public static void trackHardIncome(long amount, long total)
	{
	}

	public static void trackHardIncome(long amount, long total, string place)
	{
	}

	public static void trackHardIncome(long amount, long total, string place, string extra)
	{
	}

	public static void trackHardIncome(long amount, long total, string place, string extra, string context)
	{
	}

	public static void trackHardOutcome(long amount, long total)
	{
	}

	public static void trackHardOutcome(long amount, long total, string place)
	{
	}

	public static void trackHardOutcome(long amount, long total, string place, string extra)
	{
	}

	public static void trackHardOutcome(long amount, long total, string place, string extra, string context)
	{
	}

	public static void trackApplicationLoaded()
	{
	}

	public static void trackEventWithoutInit(string eventName, string eventExtra1)
	{
	}

	public static int GetRequestConfigTimestamp()
	{
		return 0;
	}

	public static void enablePremium()
	{
	}

	public static void disablePremium()
	{
	}

	public static bool showRateAppPopup()
	{
		return false;
	}

	public static bool showCustomRateAppPopup(int rate = 0)
	{
		return false;
	}

	public static bool IsRateAppPopupShown()
	{
		return false;
	}

	public static void revokeGdprConsent()
	{
	}

	public static bool? isGdprApplicable()
	{
		return null;
	}

	public static bool GetGdprStatus()
	{
		return false;
	}

	public static void RequestNotificationToken()
	{
	}

	public static string GetNotificationToken()
	{
		return null;
	}

	public static string getLocalizedString(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null)
	{
		return null;
	}

	public static (string, bool) getLocalizedTuple(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null)
	{
		return default;
	}

	public static bool hasLocalizedMessage(string key)
	{
		return false;
	}

	public static string GetFullCurrentLanguage()
	{
		return null;
	}

	public static (string, CultureInfo) GetFullCurrentLanguageWithCultureInfo()
	{
		return default;
	}

	public static SayKitLanguage getCurrentLanguage()
	{
		return SayKitLanguage.Afrikaans;
	}

	public static void changeLanguage(string language, Action<bool> OnLanguageChanged = null)
	{
	}

	public static void changeLanguage(SayKitLanguage language, Action<bool> OnLanguageChanged = null)
	{
	}

	public static void changeLanguage(CultureInfo cultureInfo, Action<bool> OnLanguageChanged = null)
	{
	}

	public static bool overrideSystemLanguage(SayKitLanguage language)
	{
		return false;
	}

	public static bool overrideSystemLanguage(string language)
	{
		return false;
	}

	public static bool overrideSystemLanguage(CultureInfo cultureInfo)
	{
		return false;
	}

	public static void startFPSTag(string tagName)
	{
	}

	public static void endFPSTag(string tagName)
	{
	}

	public static void startTimeFPSTag(string tagName, int seconds)
	{
	}

	public static void overrideTrackLevel(int level)
	{
	}

	public static void requestConfigMigration(string sourceVersion)
	{
	}

	public static bool RequestRemoteConfigUpdate()
	{
		return false;
	}

	public static void OpenGooglePlaySubscriptionCenter(string productId)
	{
	}

	public static int GetTotalMemory()
	{
		return 0;
	}

	public static int GetFreeMemory()
	{
		return 0;
	}

	public static void SetFPSGameContext(string data)
	{
	}

	public static void SetUnityExceptionContext(string data)
	{
	}

	public static void DisableSayKitLogs()
	{
	}

	public static void TrackInAppOffer(string place, string extra)
	{
	}

	public static void ShowMaxMediationDebug()
	{
	}

	public static bool IsDebugUser()
	{
		return false;
	}

	public static void SetPlayerId(string playerId)
	{
	}

	public static int GetPlayingTime()
	{
		return 0;
	}

	public static void RequestLiveServer(string requestName, string requestData, Action<string> onRequestResult)
	{
	}

	public static void RequestPayerPrediction(Action<LiveRequestPayerPrediction> onRequestResult)
	{
	}

	public static void SetExperimentDeviceId(string deviceId)
	{
	}

	public static string GetSessionId()
	{
		return null;
	}

	public static AttributionResponseData GetAttributionData()
	{
		return null;
	}

	public static void SetGameContext(string gameContext)
	{
	}

	public static void SetFirebaseUserId(string firebaseUserId)
	{
	}

	public static void OpenCustomUrl(string url)
	{
	}

	public static bool IsBannerEnabled()
	{
		return false;
	}

	public static void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched)
	{
	}

	public static void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched)
	{
	}

	public static void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched)
	{
	}

	public static void PurchaseProduct(SKProductInfo productInfo, Action<bool, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null, string offer = null, string placement = null)
	{
	}

	public static void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<bool, SKBillingError> onConfirmProductCompleted)
	{
	}

	public static void RestorePurchases(Action<string[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted)
	{
	}
}
