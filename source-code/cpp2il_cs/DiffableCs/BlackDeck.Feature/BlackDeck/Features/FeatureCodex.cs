namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCodex : FeatureBase, IFeatureCodex, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataModelMission, Boolean> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__15_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <GetProgressMissionsToCollect>b__15_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <GetProgressMissionsToCollect>b__15_1(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public FractionType fraction; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <GetNotClaimRewardCardsCount>b__0(string cardId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public FractionType fraction; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <GetTotalCardsCount>b__0(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public FeatureCodex <>4__this; //Field offset: 0x10
		public DateTime currentTime; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		[NullableContext(0)]
		internal bool <GetAllCards>b__0(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public FractionType fraction; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GetCardsByFraction>b__0(IConfigCard c) { }

	}

	[CompilerGenerated]
	private struct <ClaimReward>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<IDataModelItem>> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCodex <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string cardId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private ClaimRewardCardRequest <request>5__2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ClaimRewardCardRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <MarkAsSeen>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string cardId; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public Action action; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<RemoveNewFoundCardBadgeRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshFoundCards>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCodex <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<RefreshFoundCardsRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnCodexChanged; //Field offset: 0x10
	private IFeatureMissions _featureMissions; //Field offset: 0x18
	private IFeatureTimer _featureTimer; //Field offset: 0x20
	private DataFeatureCodex _dataFeatureCodex; //Field offset: 0x28
	private readonly Dictionary<FractionType, List`1<IConfigCard>> _cardsDict; //Field offset: 0x30
	private DateTime _cacheUpdateTime; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IConfigCard> _allCards; //Field offset: 0x40

	public override event Action OnCodexChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public FeatureCodex() { }

	[CompilerGenerated]
	public override void add_OnCodexChanged(Action value) { }

	private void CheckCache() { }

	[AsyncStateMachine(typeof(<ClaimReward>d__25))]
	public override UniTask<IReadOnlyList`1<IDataModelItem>> ClaimReward(string cardId, CancellationToken token) { }

	public override IEnumerable<IConfigCard> GetAllCards() { }

	public override IReadOnlyList<IDataModelItem> GetCardReward(string cardId) { }

	public override IEnumerable<IConfigCard> GetCardsByFraction(FractionType fraction) { }

	public override int GetFoundCardsCount(FractionType fraction = 0) { }

	public override int GetNewCardsCount(FractionType fraction = 0) { }

	public override int GetNotClaimRewardCardsCount(FractionType fraction = 0) { }

	public override IEnumerable<IDataModelMission> GetProgressMissionsToCollect() { }

	public override int GetTotalCardsCount(FractionType fraction = 0) { }

	private void InvokeOnCodexChanged() { }

	public override bool IsCardFound(string cardId) { }

	public override bool IsCardNew(string cardId) { }

	public override bool IsCardReward(string cardId) { }

	[AsyncStateMachine(typeof(<MarkAsSeen>d__22))]
	public override UniTask MarkAsSeen(string cardId, Action action, CancellationToken token) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<RefreshFoundCards>d__12))]
	[NullableContext(0)]
	public override UniTask<Boolean> RefreshFoundCards(CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnCodexChanged(Action value) { }

}

