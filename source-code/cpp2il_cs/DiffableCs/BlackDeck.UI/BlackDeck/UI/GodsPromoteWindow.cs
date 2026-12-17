namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GodsPromoteWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <PromoteAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GodsPromoteWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private IDeckCard <oldCard>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGodPromote> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TMP_Text titleLabel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text subtitleLabel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x130
	[SerializeField]
	private GodCard card; //Field offset: 0x138
	[SerializeField]
	private GodStars godStars; //Field offset: 0x140
	[SerializeField]
	private TMP_Text priceLabel; //Field offset: 0x148
	[SerializeField]
	private TMP_Text rewardLabel; //Field offset: 0x150
	[SerializeField]
	private UpgradeParamPanel strengthParamPanel; //Field offset: 0x158
	[SerializeField]
	private UpgradeParamPanel healthParamPanel; //Field offset: 0x160
	[SerializeField]
	private SkillUpgradePanel[] skillUpgradePanel; //Field offset: 0x168
	[SerializeField]
	private GameObject maxState; //Field offset: 0x170
	[SerializeField]
	private GameObject buttonNormalState; //Field offset: 0x178
	[SerializeField]
	private GameObject buttonMaxState; //Field offset: 0x180
	[SerializeField]
	private Transform maxStateRoot; //Field offset: 0x188
	private IFeatureGods _featureGods; //Field offset: 0x190
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x198
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1A0
	private IDeckCard _upgradedCard; //Field offset: 0x1A8
	private IDeckCard _deckCard; //Field offset: 0x1B0
	private UniTask _promoteTask; //Field offset: 0x1B8
	private int _price; //Field offset: 0x1C8
	private bool _isMaxState; //Field offset: 0x1CC
	private readonly List<SkillSlot> _skillSlots; //Field offset: 0x1D0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsPromoteWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void OnCardChanged(IDeckCard deckCard) { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnPromoteClick() { }

	public virtual void OnVisible() { }

	[AsyncStateMachine(typeof(<PromoteAsync>d__38))]
	private UniTask PromoteAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void SetupAbility(AbilitySlot slot, SkillUpgradePanel skillUpgradePanel) { }

	private void SetupMaxAbility(AbilitySlot slot) { }

	private void SetupStrength() { }

	private void TriggerOpen() { }

}

