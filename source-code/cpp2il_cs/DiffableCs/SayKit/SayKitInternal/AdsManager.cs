namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class AdsManager
{
	[CompilerGenerated]
	private static readonly AdsManager <Instance>k__BackingField; //Field offset: 0x0
	private const string ADS_PLACE_STATUS_OFF = "off"; //Field offset: 0x0
	private Action _interstitialCloseCallback; //Field offset: 0x10
	private Action<Boolean> _rewardedCallback; //Field offset: 0x18
	private long _lastInterstitialCheckTimestampMs; //Field offset: 0x20
	private long _lastRewardedCheckTimestampMs; //Field offset: 0x28
	private bool _hasInterstitialAd; //Field offset: 0x30
	private bool _hasRewardedAd; //Field offset: 0x31

	public static AdsManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static AdsManager() { }

	public AdsManager() { }

	private void AudioPause() { }

	private void AudioResume() { }

	[CompilerGenerated]
	public static AdsManager get_Instance() { }

	public void HideBanner() { }

	public bool IsInterstitialAvailable(string place, int countdown = 0) { }

	private bool IsPlaceStatusOff(string place, bool isRewarded) { }

	public bool IsRewardedAvailable(string place) { }

	public bool IsRewardedPlacementAvailable(string place) { }

	internal void OnInterstitialClosed() { }

	internal void OnRewardedClosed(bool rewarded) { }

	public void ShowBanner() { }

	public bool ShowInterstitial(string place, Action onCloseCallback = null, Action onShowCallback = null) { }

	public bool ShowInterstitialWithTimerPopUp(string place, int countdown, Action onShowCallback, Action onCloseCallback) { }

	public void ShowRewarded(string place, Action<Boolean> onCloseCallback) { }

}

