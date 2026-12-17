//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitConfig
{
	public string appKey; //Field offset: 0x10
	public string bannerAdUnitId; //Field offset: 0x18
	public string interstitialAdUnitId; //Field offset: 0x20
	public string rewardedAdUnitId; //Field offset: 0x28
	public bool attributionConfigUpdate; //Field offset: 0x30
	public Action remoteConfigUpdated; //Field offset: 0x38
	public Action<Int32> sayCatalogueRewarded; //Field offset: 0x40
	public Action<String, AdRevenueInfo> adRevenuePaid; //Field offset: 0x48
	public Action<String, AdInfo> adDisplayed; //Field offset: 0x50
	public Action<String> onDeepLinkReceived; //Field offset: 0x58
	public Action<Boolean> onSupportRequestSubmitted; //Field offset: 0x60
	public Action nonConfirmedPurchaseReceived; //Field offset: 0x68
	public bool disablePurchaseValidation; //Field offset: 0x70
	public Action showNoAdsOffer; //Field offset: 0x78
	public Action<String> notificationTokenReceived; //Field offset: 0x80
	public SayKitLanguage overrideSystemLanguage; //Field offset: 0x88
	public int overrideAnalyticSegment; //Field offset: 0x8C
	public bool disableAutoBanner; //Field offset: 0x90
	public bool disableAutoBannerTimeouts; //Field offset: 0x91
	public bool disableInterstitial; //Field offset: 0x92
	public bool customNotificationRequest; //Field offset: 0x93
	public int canvasSortingOrder; //Field offset: 0x94

	public SayKitConfig() { }

}

