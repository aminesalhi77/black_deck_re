using System;

namespace BlackDeck.Features;

public class FeatureAdInterstitial : FeatureBase, IFeatureAdInterstitial, IFeature
{
	private static ILogger Logger;

	public const string AdInterstitialPrefix = "ad_interstitial_";

	private IFeatureTutorial _featureTutorial;

	private bool _isBattle;

	private bool _isBattleSkip;

	private string _battlePlace;

	private bool _isAdsSkipEnabled;

	private Action _interstitialCallBackAction;

	private string _currentPlacement;

	public override void OnInitialized()
	{
	}

	public void BattleStart(string partPlace, Action onCallBack)
	{
	}

	public void BattleEnd(string partPlace, bool isWin, Action onCallBack)
	{
	}

	public void BattleSkipStart(string partPlace, Action onCallBack)
	{
	}

	public void BattleSkipEnd(Action onCallBack)
	{
	}

	public void BattleEndClaimLoot(bool isWin, Action onCallBack)
	{
	}

	public void EnableAdsSkip(bool isEnable)
	{
	}

	private bool IsAvailableInterstitial(string place)
	{
		return false;
	}

	private void ShowInterstitialPlace(string place, Action onCallBack)
	{
	}

	private void OnInterstitialVideoShowed()
	{
	}

	private void OnSkip(Action onCallBack)
	{
	}
}
