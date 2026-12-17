using System;

namespace SayKitInternal;

internal class AdsManager
{
	private const string ADS_PLACE_STATUS_OFF = "off";

	private Action _interstitialCloseCallback;

	private Action<bool> _rewardedCallback;

	private long _lastInterstitialCheckTimestampMs;

	private long _lastRewardedCheckTimestampMs;

	private bool _hasInterstitialAd;

	private bool _hasRewardedAd;

	public static AdsManager Instance { get; }

	public void ShowBanner()
	{
	}

	public void HideBanner()
	{
	}

	public bool IsInterstitialAvailable(string place, int countdown = 0)
	{
		return false;
	}

	public bool ShowInterstitialWithTimerPopUp(string place, int countdown, Action onShowCallback, Action onCloseCallback)
	{
		return false;
	}

	public bool ShowInterstitial(string place, Action onCloseCallback = null, Action onShowCallback = null)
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

	public void ShowRewarded(string place, Action<bool> onCloseCallback)
	{
	}

	private bool IsPlaceStatusOff(string place, bool isRewarded)
	{
		return false;
	}

	private void AudioPause()
	{
	}

	private void AudioResume()
	{
	}

	internal void OnInterstitialClosed()
	{
	}

	internal void OnRewardedClosed(bool rewarded)
	{
	}
}
