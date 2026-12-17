namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureSubscribe : FeatureBase, IFeatureSubscribe, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IConfigSubscription> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <get_Subscriptions>b__14_0(IConfigSubscription x, IConfigSubscription y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public string subscriptionId; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		[NullableContext(0)]
		internal bool <OpenSubscriptionSelector>b__0(IConfigSubscription s) { }

	}

	[CompilerGenerated]
	private sealed class <GetActiveSubscriptions>d__31 : IEnumerable<IConfigSubscription>, IEnumerable, IEnumerator<IConfigSubscription>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigSubscription <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureSubscribe <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<String> <>7__wrap1; //Field offset: 0x30

		private override IConfigSubscription System.Collections.Generic.IEnumerator<BlackDeck.IConfigSubscription>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetActiveSubscriptions>d__31(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigSubscription> System.Collections.Generic.IEnumerable<BlackDeck.IConfigSubscription>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigSubscription System.Collections.Generic.IEnumerator<BlackDeck.IConfigSubscription>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetAllSubscriptionProducts>d__32 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public FeatureSubscribe <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConfigSubscription> <>7__wrap1; //Field offset: 0x30
		[Nullable(0)]
		private IConfigSubscription <subscription>5__3; //Field offset: 0x38

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllSubscriptionProducts>d__32(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <PurchaseSubscribe>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureSubscribe <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string purchaseId; //Field offset: 0x28
		private bool <isSubscribe>5__2; //Field offset: 0x30
		private CancellationToken <token>5__3; //Field offset: 0x38
		[Nullable(0)]
		private PurchaseResult <result>5__4; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<PurchaseResult> <>u__1; //Field offset: 0x48
		private Awaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RestoreSubscribe>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureSubscribe <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ServerSubscriptionData>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FeatureSubscribe <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private string <error>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultSubscriptions>> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnSubscribeChanged; //Field offset: 0x10
	private readonly HashSet<String> _networkSubscriptions; //Field offset: 0x18
	private IFeatureIAP _featureIAP; //Field offset: 0x20
	private IFeatureApplication _featureApplication; //Field offset: 0x28
	private Dictionary<String, IConfigSubscription> _subscriptionByProductIdMap; //Field offset: 0x30
	private List<IConfigSubscription> _subscriptions; //Field offset: 0x38
	private bool _isActiveSubscriptionDirty; //Field offset: 0x40
	private IConfigSubscription _activeSubscription; //Field offset: 0x48

	public override event Action OnSubscribeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override bool IsCanceled
	{
		 get { } //Length: 164
	}

	public override bool IsSubscribe
	{
		 get { } //Length: 164
	}

	private Dictionary<String, IConfigSubscription> SubscriptionByProductIdMap
	{
		private get { } //Length: 1720
	}

	public override IReadOnlyList<IConfigSubscription> Subscriptions
	{
		 get { } //Length: 648
	}

	public FeatureSubscribe() { }

	[CompilerGenerated]
	private bool <ServerSubscriptionData>b__37_0() { }

	[CompilerGenerated]
	public override void add_OnSubscribeChanged(Action value) { }

	public override void CancelSubscribe() { }

	private void ClearRewardCache() { }

	public override bool get_IsCanceled() { }

	public override bool get_IsSubscribe() { }

	private Dictionary<String, IConfigSubscription> get_SubscriptionByProductIdMap() { }

	public override IReadOnlyList<IConfigSubscription> get_Subscriptions() { }

	public override int GetActivePurchaseOption(IConfigSubscription configSubscription) { }

	[IteratorStateMachine(typeof(<GetActiveSubscriptions>d__31))]
	private IEnumerable<IConfigSubscription> GetActiveSubscriptions() { }

	[IteratorStateMachine(typeof(<GetAllSubscriptionProducts>d__32))]
	private IEnumerable<String> GetAllSubscriptionProducts() { }

	public override void Initialize() { }

	public override bool IsSubscriptionActive(string subscriptionId) { }

	public virtual void OnInitialized() { }

	public override void OpenSubscriptionSelector(string subscriptionId, WindowOpenWhen condition = 0) { }

	public override void OpenSubscriptionSelector(WindowOpenWhen condition = 0) { }

	[AsyncStateMachine(typeof(<PurchaseSubscribe>d__22))]
	[NullableContext(0)]
	public override UniTask<Boolean> PurchaseSubscribe(string purchaseId) { }

	[CompilerGenerated]
	public override void remove_OnSubscribeChanged(Action value) { }

	[AsyncStateMachine(typeof(<RestoreSubscribe>d__30))]
	private UniTask RestoreSubscribe(CancellationToken token) { }

	public override void RestoreSubscribe() { }

	[AsyncStateMachine(typeof(<ServerSubscriptionData>d__37))]
	private UniTask ServerSubscriptionData(CancellationToken token) { }

	private void SetSubscriptionPlayerData(IConfigSubscription activeSubscription) { }

	public override bool TryGetActiveSubscription(out IConfigSubscription configSubscription) { }

	private bool TryGetActiveSubscriptionFromPlayerData(out IConfigSubscription configSubscription) { }

	public override bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription) { }

	private void UpdateStatistic() { }

	public void UpdateSubscriptionState() { }

}

