namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AscensionWindow : BaseWindowWithData<AscensionWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ICardDifference, Boolean> <>9__29_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ICardDifference, Boolean> <>9__29_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetupUI>b__29_0(ICardDifference d) { }

		[NullableContext(0)]
		internal bool <SetupUI>b__29_1(ICardDifference d) { }

	}

	[CompilerGenerated]
	private struct <SendStatistics>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public AscensionWindow <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Dictionary<String, Int32> <addStatistics>5__2; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Unique")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private CardUI mainCard; //Field offset: 0x128
	[SerializeField]
	private GameObject ascensionAlertState; //Field offset: 0x130
	[SerializeField]
	private GameObject ascensionMaxAlertState; //Field offset: 0x138
	[SerializeField]
	private GameObject ascensionCommonAlertState; //Field offset: 0x140
	[SerializeField]
	private GameObject priceState; //Field offset: 0x148
	[SerializeField]
	private GameObject textsState; //Field offset: 0x150
	[SerializeField]
	private GameObject skillSlotState; //Field offset: 0x158
	[SerializeField]
	private GameObject artifactSlotState; //Field offset: 0x160
	[SerializeField]
	[Space]
	private StatParam strengthParam; //Field offset: 0x168
	[SerializeField]
	private StatParam antiCritChanceParam; //Field offset: 0x170
	[SerializeField]
	private StatParam antiCritDamageParam; //Field offset: 0x178
	[SerializeField]
	[Space]
	private RarityPanel rarityPanel; //Field offset: 0x180
	[SerializeField]
	private PricePanel[] pricePanels; //Field offset: 0x188
	[SerializeField]
	private SwapStateButton ascendButton; //Field offset: 0x190
	[SerializeField]
	private AscensionSoul[] soulViews; //Field offset: 0x198
	private IFeatureCardAscension _featureCardAscension; //Field offset: 0x1A0
	private IFeatureCardComparison _featureCardComparison; //Field offset: 0x1A8
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1B0
	private IFeatureTutorial _featureTutorial; //Field offset: 0x1B8
	private bool _isUpgradeState; //Field offset: 0x1C0
	private IDeckCard _deckCard; //Field offset: 0x1C8
	private UniTask _cardAscensionTask; //Field offset: 0x1D0

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AscensionWindow() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnAscendTap() { }

	private void OnCardAscension(IDataEventCardAscension eventData) { }

	private void OnCardDestroyed(string id) { }

	private void OnCardTap(CardUI card) { }

	public virtual void OnCreate() { }

	public void OnMixerTap() { }

	private void OnMixSouls(ResourceType arg1, int arg2) { }

	protected virtual void OnOpen() { }

	private void OnPricePlus(PricePanel pricePanel) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SendStatistics>d__37))]
	private UniTask SendStatistics(CancellationToken token) { }

	private void SetupStatParam(BigNumber oldStat, BigNumber newStat, StatParam statParam, string format = "{0}") { }

	private void SetupUI(IDeckCard deckCard) { }

	private void TriggerOpen() { }

	private void UpdateAscendButton() { }

	private void UpdateSouls() { }

}

