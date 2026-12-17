namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GodsLevelUpWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <LevelUpAsync>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GodsLevelUpWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text titleLabel; //Field offset: 0x128
	[SerializeField]
	private TMP_Text subtitleLabel; //Field offset: 0x130
	[SerializeField]
	private GodCard godCard; //Field offset: 0x138
	[SerializeField]
	private GodStars godStars; //Field offset: 0x140
	[SerializeField]
	private CardLevelParamPanel levelParamPanel; //Field offset: 0x148
	[SerializeField]
	private CardLevelParamPanel strengthParamPanel; //Field offset: 0x150
	[SerializeField]
	private CardLevelParamPanel healthParamPanel; //Field offset: 0x158
	[SerializeField]
	private CardLevelParamPanel altarParamPanel; //Field offset: 0x160
	[SerializeField]
	private Transform paramsRoot; //Field offset: 0x168
	[SerializeField]
	private GameObject altarBG; //Field offset: 0x170
	[SerializeField]
	private GameObject maxLevelLabelState; //Field offset: 0x178
	[SerializeField]
	private GameObject buttonNormalState; //Field offset: 0x180
	[SerializeField]
	private GameObject buttonMaxState; //Field offset: 0x188
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x190
	[SerializeField]
	private TMP_Text rewardLabel; //Field offset: 0x198
	[SerializeField]
	private TMP_Text maxLevelLabelText; //Field offset: 0x1A0
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x1A8
	[SerializeField]
	private ParticlePlay fxGod; //Field offset: 0x1B0
	[SerializeField]
	private ParticlePlay fxAltar; //Field offset: 0x1B8
	[SerializeField]
	private RectTransform upgradeButtonRect; //Field offset: 0x1C0
	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels; //Field offset: 0x1C8
	[SerializeField]
	private float levelTextAnimationDuration; //Field offset: 0x1D0
	[SerializeField]
	private float levelTextScaleAnimationDuration; //Field offset: 0x1D4
	private IFeatureGods _featureGods; //Field offset: 0x1D8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1E0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1E8
	private UniTask _levelUpTask; //Field offset: 0x1F0
	private IDeckCard _upgradedCard; //Field offset: 0x200
	private IDeckCard _deckCard; //Field offset: 0x208
	private int _reward; //Field offset: 0x210
	private ResourceType _resource; //Field offset: 0x214
	private TopBarItem _resourceItem; //Field offset: 0x218
	private Tween _godLevelTextAnimation; //Field offset: 0x220
	private Tween _godLevelTextScaleAnimation; //Field offset: 0x228

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsLevelUpWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<LevelUpAsync>d__48))]
	private UniTask LevelUpAsync(CancellationToken token) { }

	private void OnCardChanged(IDeckCard deckCard) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	public void OnLevelUpPressed() { }

	public void OnLevelUpTap() { }

	protected virtual void OnOpen() { }

	public virtual void OnVisible() { }

	private void ResetAnimation() { }

	protected virtual void ResetWindow() { }

	private void StartAnimation() { }

	private void TriggerOpen() { }

}

