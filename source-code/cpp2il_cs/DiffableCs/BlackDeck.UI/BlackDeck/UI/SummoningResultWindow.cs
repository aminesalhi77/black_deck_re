namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummoningResultWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <SetupAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public SummoningResultWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Unique")]
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private RectTransform scrollContentRect; //Field offset: 0x120
	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x128
	[SerializeField]
	[Space]
	private RectTransform adsBtn; //Field offset: 0x130
	[SerializeField]
	private GameObject adsEnableStateBtn; //Field offset: 0x138
	[SerializeField]
	private GameObject adsDisableStateBtn; //Field offset: 0x140
	[SerializeField]
	private GameObject adSkipTicketIcon; //Field offset: 0x148
	[SerializeField]
	private GameObject adRewardIcon; //Field offset: 0x150
	[SerializeField]
	private GameObject summonBtn; //Field offset: 0x158
	private readonly List<SummonCardUI> _summonCards; //Field offset: 0x160
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x168
	private IFeatureSummon _featureSummon; //Field offset: 0x170
	private IReadOnlyList<ISummonItem> _summonItems; //Field offset: 0x178
	private bool _isAdRewardAvailable; //Field offset: 0x180
	private bool _isClickEnabled; //Field offset: 0x181
	private bool _isWaitAdShowed; //Field offset: 0x182

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SummoningResultWindow() { }

	public void AdsClick() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	public virtual void DisableCanvases() { }

	public virtual void EnableCanvases() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private void Hide(bool animated, bool isCheckLootOverflow) { }

	public virtual void Hide(bool animated = true) { }

	private void OnAdVideoAfterShowed(bool isShowed) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnSummon(IDataEventSummon data) { }

	protected virtual void ResetWindow() { }

	public void Setup(IReadOnlyList<ISummonItem> summonItems) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__31))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupSummonAdsBtn() { }

	public void SummonClick() { }

}

