namespace BlackDeck.Feature.BillingService;

[Nullable(0)]
[NullableContext(1)]
public class PurchasedProducts
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public bool isWaiting; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public SKInAppSubscription[] result; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <GetSubscriptions>b__0(String[] productIds, SKInAppSubscription[] subscriptions, SKBillingError error) { }

		internal bool <GetSubscriptions>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public bool isWaiting; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public SKPurchasedProduct[] result; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <GetNonConfirmedProducts>b__0(SKPurchasedProduct[] products, SKBillingError error) { }

		internal bool <GetNonConfirmedProducts>b__1() { }

	}

	[CompilerGenerated]
	private struct <GetNonConfirmedProducts>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<SKPurchasedProduct[]> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchasedProducts <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass3_0 <>8__1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetSubscriptions>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<SKInAppSubscription[]> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PurchasedProducts <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass2_0 <>8__1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IBillingService _billingService; //Field offset: 0x10

	public PurchasedProducts(IBillingService billingService) { }

	[AsyncStateMachine(typeof(<GetNonConfirmedProducts>d__3))]
	public UniTask<SKPurchasedProduct[]> GetNonConfirmedProducts(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<GetSubscriptions>d__2))]
	public UniTask<SKInAppSubscription[]> GetSubscriptions(CancellationToken cancellationToken) { }

}

