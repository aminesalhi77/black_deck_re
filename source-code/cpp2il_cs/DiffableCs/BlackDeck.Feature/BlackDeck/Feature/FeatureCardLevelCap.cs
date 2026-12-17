namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardLevelCap : FeatureBase, IFeatureCardLevelCap, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_IsUnlock>b__6_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <UpgradeLevelCap>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SourceData source; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<DataRequestUpgradeCardLevelCap> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private Action OnCardLevelCapUpgraded; //Field offset: 0x10
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x18
	private DataFeatureCardLevelCap _dataFeatureCardLevelCap; //Field offset: 0x20

	[Nullable(2)]
	public override event Action OnCardLevelCapUpgraded
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	public override int AlertsCount
	{
		 get { } //Length: 908
	}

	[Nullable(2)]
	private IConfigTownHallCardLevelCap CurrentCardLevelCapConfig
	{
		[NullableContext(2)]
		private get { } //Length: 28
	}

	public override int CurrentMaxCardLevelCap
	{
		 get { } //Length: 1128
	}

	public override bool IsUnlock
	{
		 get { } //Length: 928
	}

	public override IConfigTownHallCardLevelCap NextCardLevelCapConfig
	{
		 get { } //Length: 436
	}

	public override int NextMaxCardLevelCap
	{
		 get { } //Length: 1120
	}

	public FeatureCardLevelCap() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_OnCardLevelCapUpgraded(Action value) { }

	[NullableContext(0)]
	public override ValueTuple<Boolean, Boolean> CanUpgradeLevelCap() { }

	private void CardLevelCapUpgradedHandler(IEventBase eventBase) { }

	public override void FindLevelUpPoints() { }

	public override int get_AlertsCount() { }

	[NullableContext(2)]
	private IConfigTownHallCardLevelCap get_CurrentCardLevelCapConfig() { }

	public override int get_CurrentMaxCardLevelCap() { }

	public override bool get_IsUnlock() { }

	public override IConfigTownHallCardLevelCap get_NextCardLevelCapConfig() { }

	public override int get_NextMaxCardLevelCap() { }

	public override int GetCurrentMaxCardLevel(IDeckCard deckCard) { }

	public int GetCurrentMaxCardLevel(int rank, RarityType rarityType) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_OnCardLevelCapUpgraded(Action value) { }

	[AsyncStateMachine(typeof(<UpgradeLevelCap>d__23))]
	public override UniTask UpgradeLevelCap(SourceData source, CancellationToken token) { }

}

