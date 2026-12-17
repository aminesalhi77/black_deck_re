namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GrowthFundItem : PoolElement
{
	[CompilerGenerated]
	private struct <ClaimAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GrowthFundItem <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected GameItem lootItem; //Field offset: 0x50
	[SerializeField]
	protected TMP_Text label; //Field offset: 0x58
	[SerializeField]
	protected RectTransform unavailableState; //Field offset: 0x60
	[SerializeField]
	protected RectTransform availableState; //Field offset: 0x68
	[SerializeField]
	protected RectTransform claimedState; //Field offset: 0x70
	[SerializeField]
	protected GameObject yellowBorder; //Field offset: 0x78
	[SerializeField]
	private TMP_Text rankText; //Field offset: 0x80
	[SerializeField]
	private GameObject rankState; //Field offset: 0x88
	protected GrowthFundItemController _controller; //Field offset: 0x90
	protected UniTask _claimProcess; //Field offset: 0x98

	public GrowthFundItem() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Claim>b__12_0(IDataOfferActive x) { }

	protected void Claim() { }

	[AsyncStateMachine(typeof(<ClaimAsync>d__13))]
	private UniTask ClaimAsync() { }

	public override void OnClaim() { }

	public override void Setup(GrowthFundItemController controller) { }

}

