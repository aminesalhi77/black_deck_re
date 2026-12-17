namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class VictoryDefeatWindow : AnimationBaseWindow<VictoryDefeatWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <ShowOffersAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		[Nullable(0)]
		public VictoryDefeatWindow <>4__this; //Field offset: 0x20
		public OfferDisplayArea offerDisplayArea; //Field offset: 0x28
		[Nullable(0)]
		private IFeatureAutoGrinding <featureAutoGrinding>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Common")]
	[SerializeField]
	protected Image baseBackground; //Field offset: 0x130
	[SerializeField]
	protected CanvasGroup defaultBackground; //Field offset: 0x138
	[SerializeField]
	[Space]
	protected TMP_Text titleText; //Field offset: 0x140
	[SerializeField]
	protected TMP_Text subTitleText; //Field offset: 0x148
	[SerializeField]
	[Space]
	protected CanvasGroup infoPanel; //Field offset: 0x150
	[SerializeField]
	protected CanvasGroup buttonsPanel; //Field offset: 0x158
	[SerializeField]
	protected LootPanel lootPanel; //Field offset: 0x160
	[Header("Ribbon")]
	[SerializeField]
	[Space]
	protected VictoryDefeatRibbon defeatRibbon; //Field offset: 0x168
	[SerializeField]
	protected VictoryDefeatRibbon victoryRibbon; //Field offset: 0x170
	[SerializeField]
	protected GameObject adButtonState; //Field offset: 0x178
	[SerializeField]
	protected AdButton adButton; //Field offset: 0x180
	[SerializeField]
	protected TopPanel topPanel; //Field offset: 0x188
	[SerializeField]
	protected MoneyBoxWidget moneyBoxWidget; //Field offset: 0x190
	protected VictoryDefeatRibbon CurrentRibbon; //Field offset: 0x198
	protected IFeatureResources FeatureResources; //Field offset: 0x1A0
	protected IFeatureBattle FeatureBattle; //Field offset: 0x1A8
	protected IFeaturePreBattleWindows FeaturePreBattleWindows; //Field offset: 0x1B0
	protected IFeatureAdRewards FeatureAdRewards; //Field offset: 0x1B8
	protected IFeatureAdInterstitial FeatureAdInterstitial; //Field offset: 0x1C0
	protected IFeatureRank FeatureRank; //Field offset: 0x1C8
	protected IConfigAdRewardsBattleRewardLoot AdRewardLoot; //Field offset: 0x1D0
	protected bool WaitAdInterstitial; //Field offset: 0x1D8
	private CancellationTokenSource windowCancellationToken; //Field offset: 0x1E0
	protected List<Action> ButtonActions; //Field offset: 0x1E8

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	protected VictoryDefeatWindow() { }

	protected override void AnimationStage1() { }

	protected override void AnimationStage2() { }

	protected override void AnimationStage3() { }

	protected override void AnimationStage4() { }

	protected override void AnimationStage5() { }

	protected override void AnimationStage6() { }

	protected override void AnimationStage7() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnAdRewardBattleRewardShowed(IReadOnlyList<IDataModelItem> rewards, IReadOnlyList<IDataModelItem> applyRewards) { }

	protected void OnAfterInterstitial() { }

	public virtual void OnBack() { }

	public void OnButtonClick(int buttonIndex) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void PlayAnimation() { }

	protected virtual void ResetWindow() { }

	protected void SetAdReward(bool isAdReward, int randomSeed, IConfigAdRewardsBattleRewardLoot adRewardLoot, SourceData source, bool isChangeState) { }

	protected override void SetupAdReward(bool isChangeState) { }

	protected void ShowOffers(OfferDisplayArea offerDisplayArea) { }

	[AsyncStateMachine(typeof(<ShowOffersAsync>d__46))]
	private UniTask ShowOffersAsync(OfferDisplayArea offerDisplayArea, CancellationToken cancellationToken) { }

}

