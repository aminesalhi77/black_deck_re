namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public sealed class FeatureOfferwall : FeatureBase, IFeatureOfferwall, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkEventType> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NetworkEventType <Request>b__37_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public Offerwall offerwall; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <Receive>b__1(IDataModelLetter modelLetter) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureOfferwall <>4__this; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Loop>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureOfferwall <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<List<Offerwall>> <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Receive>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<Offerwall> offerwalls; //Field offset: 0x18
		[Nullable(0)]
		public FeatureOfferwall <>4__this; //Field offset: 0x20
		public int delay; //Field offset: 0x28
		private float <rate>5__2; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<Offerwall> <>7__wrap2; //Field offset: 0x40
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x58
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultOfferwallLoot>> <>u__3; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Request>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<List`1<Offerwall>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultOfferwallGet>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private Dictionary<String, TJPlacement> _placements; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsConnected>k__BackingField; //Field offset: 0x18
	private IFeatureMail _featureMail; //Field offset: 0x20
	private IFeatureApplication _featureApplication; //Field offset: 0x28
	private IFeatureBattle _featureBattle; //Field offset: 0x30

	private string CurrencyId
	{
		private get { } //Length: 108
	}

	private int Exchange
	{
		private get { } //Length: 108
	}

	public private override bool IsConnected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private string Key
	{
		private get { } //Length: 108
	}

	private List<String> PlacementsId
	{
		private get { } //Length: 108
	}

	public FeatureOfferwall() { }

	[CompilerGenerated]
	private bool <Loop>b__38_0() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private UniTask <PlacementContentReady>b__31_0(List<Offerwall> offerwalls) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private UniTask <PlacementRequestSuccess>b__33_0(List<Offerwall> offerwalls) { }

	[CompilerGenerated]
	private bool <Receive>b__27_0() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private UniTask <TapjoyOnOnConnectSuccess>b__36_0(List<Offerwall> offerwalls) { }

	private void Connect() { }

	private string get_CurrencyId() { }

	private int get_Exchange() { }

	[CompilerGenerated]
	public override bool get_IsConnected() { }

	private string get_Key() { }

	private List<String> get_PlacementsId() { }

	[AsyncStateMachine(typeof(<Initialize>d__16))]
	public override void Initialize() { }

	[AsyncStateMachine(typeof(<Loop>d__38))]
	private UniTask Loop() { }

	public virtual void OnDispose() { }

	public override void Open(string source, string placementId) { }

	private void PlacementContentDismiss(TJPlacement placement) { }

	private void PlacementContentReady(TJPlacement placement) { }

	private void PlacementContentShow(TJPlacement placement) { }

	private void PlacementOnRewardRequest(TJPlacement placement, TJActionRequest request, string itemId, int quantity) { }

	private void PlacementPurchaseRequest(TJPlacement placement, TJActionRequest request, string productId) { }

	private void PlacementRequestFailure(TJPlacement placement, string error) { }

	private void PlacementRequestSuccess(TJPlacement placement) { }

	[AsyncStateMachine(typeof(<Receive>d__27))]
	private UniTask Receive(List<Offerwall> offerwalls, int delay = 0) { }

	[AsyncStateMachine(typeof(<Request>d__37))]
	private UniTask<List`1<Offerwall>> Request() { }

	public override void Resume() { }

	[CompilerGenerated]
	private void set_IsConnected(bool value) { }

	public override void ShowRewardInfoPopUp() { }

	private void TapjoyOnOnAwardCurrencyResponse(string currencyName, int balance) { }

	private void TapjoyOnOnAwardCurrencyResponseFailure(string errorMessage) { }

	private void TapjoyOnOnConnectFailed(int code, string message) { }

	private void TapjoyOnOnConnectSuccess() { }

	private void TapjoyOnOnEarnedCurrency(string currencyName, int amount) { }

	private void TapjoyOnOnGetCurrencyBalanceResponse(string currencyName, int balance) { }

	private void TapjoyOnOnSpendCurrencyResponse(string currencyName, int balance) { }

}

