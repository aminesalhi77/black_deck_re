namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitConfigDTO
{
	public string appKey; //Field offset: 0x10
	public string bannerAdUnitId; //Field offset: 0x18
	public string interstitialAdUnitId; //Field offset: 0x20
	public string rewardedAdUnitId; //Field offset: 0x28
	public bool attributionConfigUpdate; //Field offset: 0x30
	public string overrideSystemLanguage; //Field offset: 0x38
	public int overrideAnalyticSegment; //Field offset: 0x40
	public bool disableAutoBanner; //Field offset: 0x44
	public bool disableAutoBannerTimeouts; //Field offset: 0x45
	public bool disableInterstitial; //Field offset: 0x46
	public bool customNotificationRequest; //Field offset: 0x47
	public bool disableBanner; //Field offset: 0x48
	public bool facebookAutoLoggingEnabled; //Field offset: 0x49
	public bool disableBilling; //Field offset: 0x4A
	public bool disablePurchaseValidation; //Field offset: 0x4B

	public SayKitConfigDTO() { }

}

