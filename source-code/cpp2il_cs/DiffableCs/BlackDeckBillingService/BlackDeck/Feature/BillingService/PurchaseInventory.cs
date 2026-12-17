namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseInventory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string transactionId; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GetInventoryItemByTransactionId>b__0(NetworkInventoryItem x) { }

	}

	[CompilerGenerated]
	private struct <ConsumeItem>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public NetworkInventoryItem item; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultConsumeItem>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateInventory>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchaseInventory <>4__this; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private NetworkRequestBase2<NetworkResultInventory> <requestInventory>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultInventory>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly INetwork _network; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<NetworkInventoryItem> _inventory; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyList<NetworkInventoryItem> Inventory
	{
		 get { } //Length: 8
	}

	public PurchaseInventory(INetwork network) { }

	[AsyncStateMachine(typeof(<ConsumeItem>d__6))]
	public UniTask ConsumeItem(NetworkInventoryItem item, CancellationToken cancellationToken) { }

	public IReadOnlyList<NetworkInventoryItem> get_Inventory() { }

	public NetworkInventoryItem GetInventoryItemByTransactionId(string transactionId) { }

	[AsyncStateMachine(typeof(<UpdateInventory>d__5))]
	public UniTask UpdateInventory(CancellationToken cancellationToken) { }

}

