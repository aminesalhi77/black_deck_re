namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureFuse : FeatureBase, IFeatureFuse, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal void <Fuse>b__0(FuseCardRequest r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public IConfigFuseResources configFuse; //Field offset: 0x10
		[Nullable(0)]
		public FeatureFuse <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string fuseId; //Field offset: 0x20

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <GetStatus>b__0(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigFuseResources, Boolean> <>9__0; //Field offset: 0x18
		[Nullable(0)]
		public Func<IConfigFuseResources, Boolean> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass35_0() { }

		[NullableContext(0)]
		internal bool <IsPossibleUseCard>b__0(IConfigFuseResources s) { }

		[NullableContext(0)]
		internal bool <IsPossibleUseCard>b__1(IConfigFuseResources s) { }

	}

	[CompilerGenerated]
	private struct <Fuse>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18
		[Nullable(0)]
		public FeatureFuse <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public string fuseId; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<FuseCardRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<String, Int32, String> OnSelectedCardChanged; //Field offset: 0x10
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x18
	private IFeatureTimer _featureTimer; //Field offset: 0x20
	private IFeatureArena _featureArena; //Field offset: 0x28
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x30
	private IFeatureMail _featureMail; //Field offset: 0x38
	private DataFeatureFuse _dataFeatureFuse; //Field offset: 0x40
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x48

	public override event Action<String, Int32, String> OnSelectedCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureFuse() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private IConfigCard <GetMainInfo>b__24_0(IConfigFuseCard fuse) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <RemoveSelectedCard>b__22_0(string c) { }

	[CompilerGenerated]
	public override void add_OnSelectedCardChanged(Action<String, Int32, String> value) { }

	public override void AlertsShowed() { }

	private void CheckCardForFuseSelect() { }

	private void CheckCardHasEquipment(IEventBase eventBase) { }

	public override List<IDeckCard> CreateSubCardData(string mainFuseId) { }

	[AsyncStateMachine(typeof(<Fuse>d__23))]
	public override UniTask Fuse(string fuseId, Action onComplete) { }

	public override IReadOnlyList<IConfigFuseCard> GetAllMainFuses() { }

	public override int GetCountAlertsInFuse() { }

	public override int GetLostFuseLimit(string fuseId) { }

	public override IReadOnlyList<IConfigCard> GetMainInfo() { }

	public override IDeckCard GetSelectedCard(string fuseId, int slotIndex) { }

	public override string GetSelectedCardId(string fuseID, int slotIndex) { }

	public override FuseCardStatus GetStatus(string fuseId, int slotIndex) { }

	public override IReadOnlyList<IConfigFuseCard> GetSubFuses(string id) { }

	public override TimeSpan GetTimer(string mainFuseId) { }

	private void InvokeOnSelectedCardChanged(IEventBase eventBase) { }

	public override bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex) { }

	public override bool IsCardIdSelected(string fuseId, string cardId) { }

	public override bool IsFuseReady(string fuseId) { }

	public override bool IsLimitedEvent(string fuseId) { }

	public override bool IsLimitedTimeEvent(string mainFuseId) { }

	public override bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig) { }

	public override bool IsPossibleUseCard(IDeckCard card) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnSelectedCardChanged(Action<String, Int32, String> value) { }

	public override void RemoveSelectedCard(List<String> cardIds) { }

	public override void SelectCard(string fuseId, int slotIndex, string fullCardId) { }

}

