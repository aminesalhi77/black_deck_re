namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardBigIconPopUp : BaseWindowWithData<CardBigIconPopUpData>, ISubWindow
{
	[CompilerGenerated]
	private struct <ClaimReward>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardBigIconPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public CardBigIconPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Unique")]
	[SerializeField]
	private DownloadImage cardIcon; //Field offset: 0x120
	[SerializeField]
	private TMP_Text storyText; //Field offset: 0x128
	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x130
	[SerializeField]
	private ImageTarget scrollImageTarget; //Field offset: 0x138
	[SerializeField]
	private GameObject rewardState; //Field offset: 0x140
	[SerializeField]
	private DailyRewardItem rewardItem; //Field offset: 0x148
	private IFeatureCodex _featureCodex; //Field offset: 0x150
	private IFeatureResources _featureResources; //Field offset: 0x158
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x160
	private IDeckCard _deckCard; //Field offset: 0x168
	private IReadOnlyList<IDataModelItem> _reward; //Field offset: 0x170
	private bool _isShowRewardState; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardBigIconPopUp() { }

	[CompilerGenerated]
	private void <SetupReward>b__21_0(IDataModelItem i) { }

	[AsyncStateMachine(typeof(<ClaimReward>d__24))]
	private UniTaskVoid ClaimReward(CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	private void OnCardDestroyed(string id) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnResourcesChanged() { }

	protected virtual void ResetWindow() { }

	protected override void SetImage(IDeckCard deckCard) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__20))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupCard() { }

	private void SetupReward() { }

	private void SetupSkin() { }

	private void ShowReward(IReadOnlyList<IDataModelItem> items) { }

}

