using System;
using System.Globalization;
using UnityEngine;

namespace SayKitInternal;

public class SayKitBridgeAndroid
{
	private class SayKitBridgeRequestLiveServerCallback : AndroidJavaProxy
	{
		public Action<string> OnRequestResult { get; set; }

		public SayKitBridgeRequestLiveServerCallback()
			: base((string)null)
		{
		}

		public void invoke(string json)
		{
		}
	}

	private class SayKitBridgePurchasedProductsCallback : AndroidJavaProxy
	{
		public Action<string[], SKInAppSubscription[], SKBillingError> OnPurchasedProductsResponse { get; set; }

		public SayKitBridgePurchasedProductsCallback()
			: base((string)null)
		{
		}

		public void invoke(string json)
		{
		}
	}

	private class SayKitBridgePurchasingProductCallback : AndroidJavaProxy
	{
		public Action<bool, SKPurchasedProduct, SKBillingError> OnPurchaseProductCompleted { get; set; }

		public SayKitBridgePurchasingProductCallback()
			: base((string)null)
		{
		}

		public void invoke(string json)
		{
		}
	}

	private class SayKitBridgeNonConfirmProductsCallback : AndroidJavaProxy
	{
		public Action<SKPurchasedProduct[], SKBillingError> OnNonConfirmedProductsFetched { get; set; }

		public SayKitBridgeNonConfirmProductsCallback()
			: base((string)null)
		{
		}

		public void invoke(string json)
		{
		}
	}

	private class SayKitBridgeProductFetchCallback : AndroidJavaProxy
	{
		public Action<SKProduct[], SKBillingError> OnProductsFetch { get; set; }

		public SayKitBridgeProductFetchCallback()
			: base((string)null)
		{
		}

		public void invoke(string json)
		{
		}
	}

	private class Callback : AndroidJavaProxy
	{
		private readonly ISayKitBridgeCallbacks listener;

		internal Callback(ISayKitBridgeCallbacks listener)
			: base((string)null)
		{
		}

		private void onAdShown(string type, string time, string network, string creativeId)
		{
		}

		private void onAdDisplayed(string type, string adInfo)
		{
		}

		private void onAdRevenuePaid(string type, string adRevenueInfo)
		{
		}

		private void onInAppProductChecked(string json)
		{
		}

		private void onInitStateChanged(int number, float progress)
		{
		}

		private void onInterstitialClosed()
		{
		}

		private void onNotificationTokenReceived(string token)
		{
		}

		private void onRemoteConfigUpdated(string path)
		{
		}

		private void onRewardedClosed(bool rewarded)
		{
		}

		private void onSayCatalogueShown(string placement)
		{
		}

		private void onLocalizationsUpdated(string data)
		{
		}

		private void onDeepLinkReceived(string data)
		{
		}

		private void onSupportResult(bool result)
		{
		}

		private void onOfferwallRewardReceived(string json)
		{
		}

		private void onNonConfirmedPurchaseReceived()
		{
		}
	}

	private static readonly AndroidJavaClass sayKitUnityBridgeJava;

	public bool IsInitialized()
	{
		return false;
	}

	public float GetInitStateProgress()
	{
		return 0f;
	}

	public int GetInitStateNumber()
	{
		return 0;
	}

	public void InitIfNeeded(string configJson, string environmentParams)
	{
	}

	public float GetBackgroundBannerSize()
	{
		return 0f;
	}

	public void HideBanner()
	{
	}

	public void ShowBanner()
	{
	}

	public bool IsInterstitialAvailable(string place, int countdown)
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

	public bool ShowInterstitial(string place, int countdown)
	{
		return false;
	}

	public bool ShowRewarded(string place)
	{
		return false;
	}

	public void TrackInterstitialOffer(string place, string extra)
	{
	}

	public void TrackRewardedOffer(string place, string extra)
	{
	}

	public int GetSubscriptionExpirationTimestamp()
	{
		return 0;
	}

	public bool IsAppStoreAvailable()
	{
		return false;
	}

	public string GetPrivacyPolicyLink()
	{
		return null;
	}

	public bool IsAppInstalled(string packageName)
	{
		return false;
	}

	public void OpenGooglePlaySubscriptionCenter(string productId)
	{
	}

	public void OpenStoreProductView(int storeId, string skadData, string storeUrl)
	{
	}

	public string OpenSupportPage(string extra)
	{
		return null;
	}

	public bool IsFacebookSdkInitialized()
	{
		return false;
	}

	public void LogFacebookEvent(string name, float valueToSum, string paramsJson)
	{
	}

	public void LogFirebaseEvent(string name, float valueToSum, string paramsJson)
	{
	}

	public void SetFirebaseUserProperty(string key, string value)
	{
	}

	public void LogCrashlytics(string message)
	{
	}

	public void LogCrashlyticsException(Exception exception)
	{
	}

	public void SetCrashlyticsParam(string key, string value)
	{
	}

	public void TrackApplicationLoaded()
	{
	}

	public void TrackAvailableMemory()
	{
	}

	public void TrackEvent(string name, long param1 = 0L, long param2 = 0L, long param3 = 0L, long param4 = 0L, string extra1 = "", string extra2 = "", string tag = "", string context = null)
	{
	}

	public void TrackLevelCompleted(int level, long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelFailed(int level, long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelStarted(int level, long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelExtraCompleted(long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelExtraFailed(long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelExtraStarted(int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelStageCompleted(long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelStageFailed(long score, int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackLevelStageStarted(int number, string extra1, string extra2, string tag, string context = null)
	{
	}

	public void TrackChunkCompleted(string paramsJson, string tag, string context = null)
	{
	}

	public void TrackChunkFailed(string paramsJson, string tag, string context = null)
	{
	}

	public void TrackChunkStarted(string name, int number, string paramsJson, string tag, string context = null)
	{
	}

	public void TrackTutorialCompleted(string context = null)
	{
	}

	public void TrackTutorialStep(string name, string step, string context = null)
	{
	}

	public void TrackItem(string name, int ownedItems, int sourceType, string paramsJson, string context = null)
	{
	}

	public void TrackItemLoss(string name, int ownedItems, int sourceType, string paramsJson, string context = null)
	{
	}

	public void TrackClick(string screen, string element, string context = null)
	{
	}

	public void TrackScreen(string screen, string context = null)
	{
	}

	public void TrackHardIncome(long amount, long total, string place, string extra, string context = null)
	{
	}

	public void TrackHardOutcome(long amount, long total, string place, string extra, string context = null)
	{
	}

	public void TrackSoftIncome(long amount, long total, string place, string extra, string context = null)
	{
	}

	public void TrackSoftOutcome(long amount, long total, string place, string extra, string context = null)
	{
	}

	public void CheckInAppProduct(string json)
	{
	}

	public int GetRequestConfigTimestamp()
	{
		return 0;
	}

	public void RequestConfigMigration(string sourceVersion)
	{
	}

	public bool RequestRemoteConfigUpdate()
	{
		return false;
	}

	public bool ShowCustomRateAppPopup(int rate)
	{
		return false;
	}

	public bool ShowRateAppPopup()
	{
		return false;
	}

	public bool IsPremium()
	{
		return false;
	}

	public void DisablePremium()
	{
	}

	public void EnablePremium()
	{
	}

	public bool GetGdprStatus()
	{
		return false;
	}

	public bool IsGdprApplicable()
	{
		return false;
	}

	public void RevokeGdprConsent()
	{
	}

	public string GetNotificationToken()
	{
		return null;
	}

	public void RequestNotificationToken()
	{
	}

	public string GetLocalizedString(string key, string val1, string val2, string val3, string val4, string val5)
	{
		return null;
	}

	public string GetLocalizedTuple(string key, string val1, string val2, string val3, string val4, string val5)
	{
		return null;
	}

	public bool HasLocalizedMessage(string key)
	{
		return false;
	}

	public SayKitLanguage GetCurrentLanguage()
	{
		return SayKitLanguage.Afrikaans;
	}

	public string GetFullCurrentLanguage()
	{
		return null;
	}

	public (string, CultureInfo) GetFullCurrentLanguageWithCultureInfo()
	{
		return default;
	}

	public bool OverrideSystemLanguage(string language)
	{
		return false;
	}

	public string PrioritizedLanguages()
	{
		return null;
	}

	public int GetFreeMemory()
	{
		return 0;
	}

	public int GetTotalMemory()
	{
		return 0;
	}

	public string GetRuntimeInfo()
	{
		return null;
	}

	public string GetAdvertisingId()
	{
		return null;
	}

	public string GetAppVersion()
	{
		return null;
	}

	public string GetDeviceId()
	{
		return null;
	}

	public string GetDeviceModel()
	{
		return null;
	}

	public string GetDeviceOs()
	{
		return null;
	}

	public string GetLanguage()
	{
		return null;
	}

	public int GetAppVersionCode()
	{
		return 0;
	}

	public string GetAppVersionFullName()
	{
		return null;
	}

	public string GetAppVersionOriginalName()
	{
		return null;
	}

	public int GetSdkVersionCode()
	{
		return 0;
	}

	public string GetSdkVersionName()
	{
		return null;
	}

	public string GetThermalState()
	{
		return null;
	}

	public void ChangeLanguage(int language)
	{
	}

	public void DisableLogs()
	{
	}

	public void OverrideTrackLevel(int level)
	{
	}

	public void ShowMaxMediationDebug()
	{
	}

	public void ShowSayCatalogue(string placement, string catalogParams = "")
	{
	}

	public void TrackSayCatalogueOffer(string sourceType)
	{
	}

	public bool GetRateAppShown()
	{
		return false;
	}

	public string GetATTStatus()
	{
		return null;
	}

	public void TrackInAppOffer(string place, string extra)
	{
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

	public void SetExperimentDeviceId(string deviceId)
	{
	}

	public string GetSessionId()
	{
		return null;
	}

	public string GetSystemProxy()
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

	public void GetAvailableProducts(SKProductInfo[] productInfos, Action<SKProduct[], SKBillingError> onAvailableProductsFetched)
	{
	}

	public void GetPurchasedProducts(Action<string[], SKInAppSubscription[], SKBillingError> onPurchasedProductsFetched)
	{
	}

	public void GetNonConfirmedProducts(Action<SKPurchasedProduct[], SKBillingError> onNonConfirmedProductsFetched)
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

	public void SetCallbacks(ISayKitBridgeCallbacks listener)
	{
	}
}
