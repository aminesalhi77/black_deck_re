using System;
using SayKitInternal;

public class SayKitConfig
{
	public string appKey;

	public string bannerAdUnitId;

	public string interstitialAdUnitId;

	public string rewardedAdUnitId;

	public bool attributionConfigUpdate;

	public Action remoteConfigUpdated;

	public Action<int> sayCatalogueRewarded;

	public Action<string, AdRevenueInfo> adRevenuePaid;

	public Action<string, AdInfo> adDisplayed;

	public Action<string> onDeepLinkReceived;

	public Action<bool> onSupportRequestSubmitted;

	public Action nonConfirmedPurchaseReceived;

	public bool disablePurchaseValidation;

	public Action showNoAdsOffer;

	public Action<string> notificationTokenReceived;

	public SayKitLanguage overrideSystemLanguage;

	public int overrideAnalyticSegment;

	public bool disableAutoBanner;

	public bool disableAutoBannerTimeouts;

	public bool disableInterstitial;

	public bool customNotificationRequest;

	public int canvasSortingOrder;
}
