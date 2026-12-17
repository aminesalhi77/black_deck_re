using System;
using System.Collections.Generic;
using System.Globalization;

namespace SayKitInternal;

public class SKManager
{
	public int Version;

	private static SKManager _instance;

	public int InitCount;

	private EInitState _initState;

	public static SKManager Instance => null;

	public SayKitConfig Config { get; private set; }

	public RemoteConfig RemoteConfig => null;

	public RuntimeInfo RuntimeInfo => null;

	public SayKitGameConfig GameConfig => null;

	public string BuildVersion => null;

	public EInitState GetInitState => EInitState.None;

	public bool IsInitialized => false;

	public float InitializedProgress { get; private set; }

	public bool IsPremium => false;

	internal void UpdateInitState(int number, float progress)
	{
	}

	public void Initialize(SayKitConfig sayKitConfig)
	{
	}

	private void OnSayKitInitialized()
	{
	}

	public void EnablePremium()
	{
	}

	public void DisablePremium()
	{
	}

	public void ShowBanner(bool isExternalCall = false)
	{
	}

	public void HideBanner(bool isExternalCall = false)
	{
	}

	public float GetBackgroundBannerSize()
	{
		return 0f;
	}

	public bool IsInterstitialAvailable(string place, int countdown = 0)
	{
		return false;
	}

	public bool IsRewardedAvailable(string place)
	{
		return false;
	}

	public bool IsRewardedPlacementAvailable(string place)
	{
		return false;
	}

	public bool ShowInterstitial(string place, Action onCloseCallback = null)
	{
		return false;
	}

	public bool ShowInterstitialWithPopup(string place, int countdown, Action onShowCallback = null, Action onCloseCallback = null)
	{
		return false;
	}

	public void ShowRewarded(string place, Action<bool> onCloseCallback)
	{
	}

	public void TrackInterstitialOffer(string place, string extra)
	{
	}

	public void TrackRewardedOffer(string place, string extra)
	{
	}

	public bool IsFacebookSDKInitialized()
	{
		return false;
	}

	public void LogFacebookEvent(string logEvent, float valueToSum, Dictionary<string, object> parameters = null)
	{
	}

	public void LogFirebaseEvent(string eventName, string paramName, object paramValue)
	{
	}

	public void LogFirebaseEvent(string eventName, float valueToSum, Dictionary<string, object> parameters = null)
	{
	}

	public void LogFirebaseEvent(string eventName, string extraParam = "")
	{
	}

	public void SetCrashlyticsParam(string paramName, string paramValue)
	{
	}

	public void LogCrashlyticsException(Exception exception)
	{
	}

	public void LogCrashlytics(string message)
	{
	}

	public void SetFirebaseUserProperty(string key, string value = "")
	{
	}

	public void TrackLevelStarted(string tag = "", int level = 0, long score = 0L, string extra1 = "", int number = 0, string extra2 = "", string context = null)
	{
	}

	public void TrackLevelCompleted(string tag = "", int level = 0, long score = 0L, string extra1 = "", int number = 0, string extra2 = "", string context = null)
	{
	}

	public void TrackLevelFailed(string tag = "", int level = 0, long score = 0L, string extra1 = "", int number = 0, string extra2 = "", string context = null)
	{
	}

	public void TrackLevelExtraStarted(string tag = "", int number = 0, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackLevelExtraCompleted(string tag = "", long score = 0L, int number = 0, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackLevelExtraFailed(string tag = "", long score = 0L, int number = 0, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackLevelStageStarted(string tag = "", int number = 0, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackLevelStageCompleted(string tag = "", int number = 0, long score = 0L, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackLevelStageFailed(string tag = "", int number = 0, long score = 0L, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackChunkStarted(string name, int sequenceNumber, Dictionary<string, object> customData = null, string tag = "", string context = null)
	{
	}

	public void TrackChunkCompleted(Dictionary<string, object> customData = null, string tag = "", string context = null)
	{
	}

	public void TrackChunkFailed(Dictionary<string, object> customData = null, string tag = "", string context = null)
	{
	}

	public void TrackTutorialCompleted()
	{
	}

	public void TrackTutorialCompleted(string context)
	{
	}

	public void TrackTutorialStep(string tutorialName, string stepName, string context = null)
	{
	}

	public void TrackEvent(string eventName = "", string tag = "", long param1 = 0L, long param2 = 0L, long param3 = 0L, string extra1 = "", string extra2 = "", string context = null)
	{
	}

	public void TrackItem(string item, string context = null)
	{
	}

	public void TrackItem(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData, string context = null)
	{
	}

	public void TrackItem(string item, int ownedItems, string customData, SourceType sourceId, string context = null)
	{
	}

	public void TrackItemLoss(string item, int ownedItems, SourceType sourceId, Dictionary<string, object> customData, string context = null)
	{
	}

	public void TrackItemLoss(string item, int ownedItems, string customData, SourceType sourceId, string context = null)
	{
	}

	public void TrackScreen(string screen, string context = null)
	{
	}

	public void TrackClick(string screen, string element, string context = null)
	{
	}

	public void TrackSoftIncome(long amount, long total, string place = "", string extra = "", string context = null)
	{
	}

	public void TrackSoftOutcome(long amount, long total, string place = "", string extra = "", string context = null)
	{
	}

	public void TrackHardIncome(long amount, long total, string place = "", string extra = "", string context = null)
	{
	}

	public void TrackHardOutcome(long amount, long total, string place = "", string extra = "", string context = null)
	{
	}

	public void TrackApplicationLoaded()
	{
	}

	public void TrackEventWithoutInit(string name, string extra1)
	{
	}

	public int GetRequestConfigTimestamp()
	{
		return 0;
	}

	public string OpenSupportPage(string extra)
	{
		return null;
	}

	public string GetPrivacyPolicyLink()
	{
		return null;
	}

	public bool ShowRateAppPopup()
	{
		return false;
	}

	public bool ShowCustomRateAppPopup(int rate)
	{
		return false;
	}

	public bool IsRateAppPopupShown()
	{
		return false;
	}

	public void RevokeGdprConsent()
	{
	}

	public bool IsGdprApplicable()
	{
		return false;
	}

	public bool GetGdprStatus()
	{
		return false;
	}

	public void RequestNotificationToken()
	{
	}

	public string GetNotificationToken()
	{
		return null;
	}

	public string GetLocalizedString(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null)
	{
		return null;
	}

	public (string, bool) GetLocalizedTuple(string key, string val1 = null, string val2 = null, string val3 = null, string val4 = null, string val5 = null)
	{
		return default;
	}

	public bool HasLocalizedMessage(string key)
	{
		return false;
	}

	public string GetFullCurrentLanguage()
	{
		return null;
	}

	public (string, CultureInfo) GetFullCurrentLanguageWithCultureInfo()
	{
		return default;
	}

	public SayKitLanguage GetCurrentSayKitLanguage()
	{
		return SayKitLanguage.Afrikaans;
	}

	public void StartFPSTag(string tagName)
	{
	}

	public void EndFPSTag(string tagName)
	{
	}

	public void StartTimeFPSTag(string tagName, int seconds)
	{
	}

	public void ChangeLanguage(string language, Action<bool> OnLanguageChanged = null)
	{
	}

	public void ChangeLanguage(SayKitLanguage language, Action<bool> OnLanguageChanged = null)
	{
	}

	public void ChangeLanguage(CultureInfo cultureInfo, Action<bool> OnLanguageChanged = null)
	{
	}

	public bool OverrideSystemLanguage(string language)
	{
		return false;
	}

	public bool OverrideSystemLanguage(SayKitLanguage language)
	{
		return false;
	}

	public bool OverrideSystemLanguage(CultureInfo cultureInfo)
	{
		return false;
	}

	public void OverrideTrackLevel(int level)
	{
	}

	public void RequestConfigMigration(string sourceVersion)
	{
	}

	public bool RequestRemoteConfigUpdate()
	{
		return false;
	}

	public void OpenGooglePlaySubscriptionCenter(string productId)
	{
	}

	public int GetTotalMemory()
	{
		return 0;
	}

	public int GetFreeMemory()
	{
		return 0;
	}

	public void SetFPSGameContext(string data)
	{
	}

	public void DisableSayKitLogs()
	{
	}

	public void SetUnityExceptionContext(string data)
	{
	}

	public void TrackInAppOffer(string place, string extra)
	{
	}

	public void ShowMaxMediationDebug()
	{
	}

	public bool IsDebugUser()
	{
		return false;
	}

	public void SetPlayerId(string playerId)
	{
	}

	public int GetPlayingTime()
	{
		return 0;
	}

	public void RequestLiveServer(string requestName, string requestData, Action<string> onRequestResult)
	{
	}

	public void RequestPayerPrediction(Action<LiveRequestPayerPrediction> onRequestResult)
	{
	}

	public void SetExperimentDeviceId(string deviceId)
	{
	}

	public string GetSessionId()
	{
		return null;
	}

	public AttributionResponseData GetAttributionData()
	{
		return null;
	}

	public void SetGameContext(string gameContext)
	{
	}

	public void SetFirebaseUserId(string firebaseUserId)
	{
	}

	public void OpenCustomUrl(string url)
	{
	}

	public bool IsBannerEnabled()
	{
		return false;
	}

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched)
	{
	}

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched)
	{
	}

	public void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched)
	{
	}

	public void PurchaseProduct(SKProductInfo productInfo, string offer, string placement, Action<bool, SKPurchasedProduct, SKBillingError> onPurchaseProductCompleted, SKPurchaseOptions options = null)
	{
	}

	public void ConfirmPurchase(SKPurchasedProduct purchasedProduct, Action<bool, SKBillingError> onConfirmProductCompleted)
	{
	}

	public void RestorePurchases(Action<string[], SKInAppSubscription[], SKBillingError> onRestorePurchasesCompleted)
	{
	}
}
