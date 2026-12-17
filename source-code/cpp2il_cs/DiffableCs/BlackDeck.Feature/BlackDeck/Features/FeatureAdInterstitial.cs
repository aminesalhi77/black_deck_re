namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAdInterstitial : FeatureBase, IFeatureAdInterstitial, IFeature
{
	private static ILogger Logger; //Field offset: 0x0
	public const string AdInterstitialPrefix = "ad_interstitial_"; //Field offset: 0x0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x10
	private bool _isBattle; //Field offset: 0x18
	private bool _isBattleSkip; //Field offset: 0x19
	private string _battlePlace; //Field offset: 0x20
	private bool _isAdsSkipEnabled; //Field offset: 0x28
	private Action _interstitialCallBackAction; //Field offset: 0x30
	private string _currentPlacement; //Field offset: 0x38

	private static FeatureAdInterstitial() { }

	public FeatureAdInterstitial() { }

	public override void BattleEnd(string partPlace, bool isWin, Action onCallBack) { }

	public override void BattleEndClaimLoot(bool isWin, Action onCallBack) { }

	public override void BattleSkipEnd(Action onCallBack) { }

	public override void BattleSkipStart(string partPlace, Action onCallBack) { }

	public override void BattleStart(string partPlace, Action onCallBack) { }

	public override void EnableAdsSkip(bool isEnable) { }

	private bool IsAvailableInterstitial(string place) { }

	public virtual void OnInitialized() { }

	private void OnInterstitialVideoShowed() { }

	private void OnSkip(Action onCallBack) { }

	private void ShowInterstitialPlace(string place, Action onCallBack) { }

}

