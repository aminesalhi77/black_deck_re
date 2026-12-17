namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressionOfferItem : BaseOfferPanel
{
	[CompilerGenerated]
	private struct <PurchaseProcess>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ProgressionOfferItem <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<PurchaseResult> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupReal>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ProgressionOfferItem <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string FormatLock = "<size=135%><sprite name=Lock></size> <voffset=0.12em><color=#d9d9d9>{0}</color></voffset>"; //Field offset: 0x0
	private const string LoadingKey = "Windows.Offers.Loading"; //Field offset: 0x0
	private const string FormatGem = "<sprite name=Gem> {0}"; //Field offset: 0x0
	private const string FormatCoin = "<sprite name=Coin> {0}"; //Field offset: 0x0
	[SerializeField]
	private DownloadImage background; //Field offset: 0xB8
	[SerializeField]
	private List<OfferItem> rewards; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text claimText; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text lockText; //Field offset: 0xD8
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private DefaultButton buyButton; //Field offset: 0xE8
	[SerializeField]
	private DefaultButton claimButton; //Field offset: 0xF0
	[SerializeField]
	private DefaultButton lockButton; //Field offset: 0xF8
	private ProgressionOfferPanel _panel; //Field offset: 0x100
	private IOfferConfig _buyOfferConfig; //Field offset: 0x108
	private UniTask _buyOffer; //Field offset: 0x110
	private bool _setupRealBreak; //Field offset: 0x120

	public CanvasGroup CanvasGroup
	{
		 get { } //Length: 8
	}

	public ProgressionOfferItem() { }

	[CompilerGenerated]
	private bool <SetupReal>b__29_0() { }

	[CompilerGenerated]
	private void <ShowReward>b__28_0() { }

	public CanvasGroup get_CanvasGroup() { }

	protected virtual void OnBuyCallBack(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	public void OnBuyTap() { }

	public void OnLockTap() { }

	[AsyncStateMachine(typeof(<PurchaseProcess>d__27))]
	private UniTask PurchaseProcess(CancellationToken token) { }

	public virtual void ResetElement() { }

	public void SetButtonsState(bool isEnabled) { }

	private void SetState(bool isBuyState = false, bool isClaimState = false, bool isLockState = false) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	public void Setup(IDataOfferActive progress, SourceType source, ProgressionOfferPanel panel, bool isLocked) { }

	[AsyncStateMachine(typeof(<SetupReal>d__29))]
	private UniTaskVoid SetupReal(CancellationToken token) { }

	private void SetupResource() { }

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	public void Unlock() { }

}

