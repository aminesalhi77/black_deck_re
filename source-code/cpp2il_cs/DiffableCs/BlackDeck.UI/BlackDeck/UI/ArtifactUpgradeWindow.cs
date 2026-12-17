namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ArtifactUpgradeWindow : BaseWindowWithData<ArtifactUpgradeWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass104_0
	{
		public int level; //Field offset: 0x10

		public <>c__DisplayClass104_0() { }

		[NullableContext(0)]
		internal bool <UpdateInfo>b__0(ButtonLevelState b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass119_0
	{
		[Nullable(0)]
		public ArtifactUpgradeWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public Action action; //Field offset: 0x18

		public <>c__DisplayClass119_0() { }

		internal void <SetTimer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass99_0
	{
		public int toLevel; //Field offset: 0x10

		public <>c__DisplayClass99_0() { }

		[NullableContext(0)]
		internal bool <OnUpgradeInfoTap>b__0(ButtonLevelState b) { }

	}

	[CompilerGenerated]
	private struct <OnAutoUpgradeTapAsync>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ArtifactUpgradeWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private AutoUpgradePopupData <data>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	internal class ButtonLevelState
	{
		[Nullable(1)]
		public GameObject buttonState; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public ButtonLevelState() { }

	}

	private const float FastAnimationFactor = 0.5; //Field offset: 0x0
	private const float BaseAnimationFactor = 1; //Field offset: 0x0
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private RectTransform infoButtonRect; //Field offset: 0x128
	[SerializeField]
	private SetPanel setPanel; //Field offset: 0x130
	[SerializeField]
	private ArtifactCard artifactCard; //Field offset: 0x138
	[SerializeField]
	private TMP_Text artifactNameText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text chanceText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x150
	[SerializeField]
	private GameObject equippedState; //Field offset: 0x158
	[SerializeField]
	private GameObject chanceState; //Field offset: 0x160
	[SerializeField]
	private GameObject textNormalState; //Field offset: 0x168
	[SerializeField]
	private GameObject textMaxState; //Field offset: 0x170
	[SerializeField]
	private GameObject maxState; //Field offset: 0x178
	[SerializeField]
	private GameObject arrowState; //Field offset: 0x180
	[SerializeField]
	private GameObject progressFillState; //Field offset: 0x188
	[SerializeField]
	private RectTransform arrowRectTransform; //Field offset: 0x190
	[SerializeField]
	private Slider levelProgress; //Field offset: 0x198
	[SerializeField]
	private Slider levelAnimationProgress; //Field offset: 0x1A0
	[SerializeField]
	private ButtonLevelState[] buttonLevelStates; //Field offset: 0x1A8
	[SerializeField]
	private ArtifactUpgradeStats artifactUpgradeStats; //Field offset: 0x1B0
	[SerializeField]
	private GameObject upgradeState; //Field offset: 0x1B8
	[SerializeField]
	private GameObject upgradeProcessState; //Field offset: 0x1C0
	[SerializeField]
	private CoinButton coinButton; //Field offset: 0x1C8
	[SerializeField]
	private CanvasGroup artifactNameCanvasGroup; //Field offset: 0x1D0
	[SerializeField]
	private CanvasGroup upgradingCanvasGroup; //Field offset: 0x1D8
	[SerializeField]
	private CanvasGroup successCanvasGroup; //Field offset: 0x1E0
	[SerializeField]
	private CanvasGroup failedCanvasGroup; //Field offset: 0x1E8
	[SerializeField]
	private Transform successTransform; //Field offset: 0x1F0
	[SerializeField]
	private Transform failedTransform; //Field offset: 0x1F8
	[SerializeField]
	private Transform levelTransform; //Field offset: 0x200
	[SerializeField]
	private GameObject progressUpgradeState; //Field offset: 0x208
	[SerializeField]
	private GameObject progressFailedState; //Field offset: 0x210
	[SerializeField]
	private GameObject upgradeEffectUpgradeState; //Field offset: 0x218
	[SerializeField]
	private GameObject upgradeEffectFailedState; //Field offset: 0x220
	[SerializeField]
	private GameObject upgradeEffectState; //Field offset: 0x228
	[SerializeField]
	private GameObject successEffectState; //Field offset: 0x230
	[SerializeField]
	private CanvasGroup successEffectCanvasGroup; //Field offset: 0x238
	[SerializeField]
	private CanvasGroup successEffectLightCanvasGroup; //Field offset: 0x240
	[SerializeField]
	private Transform successLevelEffectTransform; //Field offset: 0x248
	[SerializeField]
	private Transform failedLevelEffectTransform; //Field offset: 0x250
	[SerializeField]
	private CanvasGroup successLevelEffectCanvasGroup; //Field offset: 0x258
	[SerializeField]
	private CanvasGroup failedLevelEffectCanvasGroup; //Field offset: 0x260
	[SerializeField]
	private Transform upgradeEffectTransform; //Field offset: 0x268
	[SerializeField]
	private Transform successEffectTransform; //Field offset: 0x270
	[SerializeField]
	private CardAttributePanel cardAttributePanel; //Field offset: 0x278
	private IFeatureLevelUpEquipment _featureLevelUpEquipment; //Field offset: 0x280
	private IFeatureTutorial _featureTutorial; //Field offset: 0x288
	private IDataModelEquipment _equipment; //Field offset: 0x290
	[Nullable(2)]
	private IDeckCard _deckCard; //Field offset: 0x298
	private IDataLevelUpEquipmentChanged _levelUpEvent; //Field offset: 0x2A0
	private EUpgradeOption _upgradeOption; //Field offset: 0x2A8
	private Tween _fadeVisibleAnimation; //Field offset: 0x2B0
	private Tween _fadeInvisibleAnimation; //Field offset: 0x2B8
	private Tween _bounceAnimation; //Field offset: 0x2C0
	private Tween _progressAnimation; //Field offset: 0x2C8
	private Tween _upgradeEffectScaleAnimation; //Field offset: 0x2D0
	private Tween _successEffectScaleAnimation; //Field offset: 0x2D8
	private Tween _successEffectFadeAnimation; //Field offset: 0x2E0
	private Tween _successEffectLightAnimation; //Field offset: 0x2E8
	private Tween _levelEffectBounceAnimation; //Field offset: 0x2F0
	private Tween _levelEffectFadeAnimation; //Field offset: 0x2F8
	private Sequence _timerSequence; //Field offset: 0x300
	private bool _isAnimationState; //Field offset: 0x308
	private bool _isFastAnimation; //Field offset: 0x309
	private float _animationFactor; //Field offset: 0x30C

	private float BounceDuration
	{
		private get { } //Length: 20
	}

	private float FadeDuration
	{
		private get { } //Length: 20
	}

	private float FailedDelayDuration
	{
		private get { } //Length: 20
	}

	private float FailedEffectDelayDuration
	{
		private get { } //Length: 20
	}

	private float FailedEffectDuration
	{
		private get { } //Length: 20
	}

	private float LevelEffectBounceDuration
	{
		private get { } //Length: 20
	}

	private float LevelEffectFadeDuration
	{
		private get { } //Length: 20
	}

	private float ProgressDuration
	{
		private get { } //Length: 16
	}

	private float SuccessDelayDuration
	{
		private get { } //Length: 20
	}

	private float SuccessEffectDuration
	{
		private get { } //Length: 20
	}

	private float SuccessEffectLightDuration
	{
		private get { } //Length: 20
	}

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ArtifactUpgradeWindow() { }

	[CompilerGenerated]
	private void <EndAnimation>b__116_0() { }

	[CompilerGenerated]
	private float <FailedEndAnimation>b__114_0() { }

	[CompilerGenerated]
	private void <FailedEndAnimation>b__114_1(float v) { }

	[CompilerGenerated]
	private void <FailedEndAnimation>b__114_2() { }

	[CompilerGenerated]
	private void <FailedEndAnimation>b__114_3() { }

	[CompilerGenerated]
	private void <HideTitleText>b__118_0() { }

	[CompilerGenerated]
	private void <HideTitleText>b__118_1() { }

	[CompilerGenerated]
	private void <HideTitleText>b__118_2() { }

	[CompilerGenerated]
	private void <HideTitleText>b__118_3() { }

	[CompilerGenerated]
	private float <ProgressAnimation>b__108_0() { }

	[CompilerGenerated]
	private void <ProgressAnimation>b__108_1(float v) { }

	[CompilerGenerated]
	private void <ProgressAnimation>b__108_2() { }

	[CompilerGenerated]
	private void <ProgressAnimation>b__108_3() { }

	[CompilerGenerated]
	private void <ShowFailedAnimation>b__113_0() { }

	[CompilerGenerated]
	private void <ShowFailedAnimation>b__113_1() { }

	[CompilerGenerated]
	private void <ShowFailedAnimation>b__113_2() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_0() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_1() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_2() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_3() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_4() { }

	[CompilerGenerated]
	private void <ShowSuccessAnimation>b__111_5() { }

	[CompilerGenerated]
	private void <ShowUpgradingAnimation>b__107_0() { }

	[CompilerGenerated]
	private void <SuccessEndAnimation>b__112_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void CheckEnd() { }

	private void EndAnimation() { }

	private void FailedEndAnimation() { }

	private float get_BounceDuration() { }

	private float get_FadeDuration() { }

	private float get_FailedDelayDuration() { }

	private float get_FailedEffectDelayDuration() { }

	private float get_FailedEffectDuration() { }

	private float get_LevelEffectBounceDuration() { }

	private float get_LevelEffectFadeDuration() { }

	private float get_ProgressDuration() { }

	private float get_SuccessDelayDuration() { }

	private float get_SuccessEffectDuration() { }

	private float get_SuccessEffectLightDuration() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void HideTitleText() { }

	private bool IsStopUpgrading() { }

	private void LevelUpEquipment() { }

	public void OnAutoUpgradeTap() { }

	[AsyncStateMachine(typeof(<OnAutoUpgradeTapAsync>d__103))]
	private UniTask OnAutoUpgradeTapAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnInfoTap() { }

	private void OnLevelUpEquipmentChanged(IDataLevelUpEquipmentChanged levelUpEvent) { }

	protected virtual void OnOpen() { }

	public void OnStopTap() { }

	public void OnUpgradeInfoTap(int toLevel) { }

	public void OnUpgradeTap() { }

	public virtual void OnVisible() { }

	private void ProgressAnimation() { }

	private void ResetAnimation() { }

	private void ResetAnimationStates() { }

	protected virtual void ResetWindow() { }

	private void RestartAnimation() { }

	private void SetTimer(float duration, Action action) { }

	private void SetUpgradeState(bool isUpgradeState) { }

	private void ShowFailedAnimation() { }

	private void ShowSuccessAnimation() { }

	private void ShowUpgradingAnimation() { }

	private void StartAnimation() { }

	private void SuccessEndAnimation() { }

	private void UpdateInfo() { }

}

