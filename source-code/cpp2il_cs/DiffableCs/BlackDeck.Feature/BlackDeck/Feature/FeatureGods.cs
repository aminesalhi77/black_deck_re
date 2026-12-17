namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public class FeatureGods : FeatureBase, IFeatureGods, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__23_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__25_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__43_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__50_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__50_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_Altars>b__25_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <get_Gods>b__23_0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <RefreshLevelUpAlertsList>b__50_0(IDeckCard card) { }

		[NullableContext(0)]
		internal int <RefreshLevelUpAlertsList>b__50_1(IDeckCard card) { }

		[NullableContext(0)]
		internal string <RequestFoundCardChange>b__43_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public string cardName; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		[NullableContext(0)]
		internal bool <GetUnlockPrice>b__0(IFragmentSummonCardConfig f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		[NullableContext(0)]
		internal bool <RequestFoundCardChange>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public int minLevel; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDeckCard> readyList; //Field offset: 0x18

		public <>c__DisplayClass50_0() { }

		[NullableContext(0)]
		internal bool <RefreshLevelUpAlertsList>b__2(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		[Nullable(0)]
		public IDataModelCard dataDeckCard; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		[NullableContext(0)]
		internal bool <RefreshCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <LevelUp>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeckCard dataDeckCard; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGodsLevelUp> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int AltarsTopLevelUpAlertsCount = 1; //Field offset: 0x0
	private const int GodsTopLevelUpAlertsCount = 5; //Field offset: 0x0
	private const int LevelUpDiffLevelAlert = 10; //Field offset: 0x0
	[CompilerGenerated]
	private Action<IDeckCard> OnCardChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnCardsChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnShardsChanged; //Field offset: 0x20
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x28
	private IFeatureArena _featureArena; //Field offset: 0x30
	private IFeatureDecks _featureDecks; //Field offset: 0x38
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x40
	private DataFeatureGods _dataFeatureGods; //Field offset: 0x48
	private readonly List<IDeckCard> _cards; //Field offset: 0x50
	private readonly List<IDeckCard> _altarsLevelUpReadyList; //Field offset: 0x58
	private readonly List<IDeckCard> _godsLevelUpReadyList; //Field offset: 0x60

	public override event Action<IDeckCard> OnCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnCardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnShardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IEnumerable<IDeckCard> Altars
	{
		 get { } //Length: 268
	}

	public override IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 1400
	}

	public override IEnumerable<IDeckCard> Gods
	{
		 get { } //Length: 268
	}

	public FeatureGods() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckAlreadyAttacked>b__57_0(IDeckCard c) { }

	[CompilerGenerated]
	public override void add_OnCardChanged(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public override void add_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnShardsChanged(Action value) { }

	public override bool CheckAlreadyAttacked() { }

	public override bool CheckLevelUpPrice(IDeckCard deckCard) { }

	public override bool CheckPromotePrice(IDeckCard deckCard) { }

	public override IEnumerable<IDeckCard> get_Altars() { }

	public override IReadOnlyList<IDeckCard> get_Cards() { }

	public override IEnumerable<IDeckCard> get_Gods() { }

	public override IConfigCard GetCardConfigFromShardId(string shardId, bool isGod) { }

	public override string GetCardSpriteStatic(string cardImage) { }

	public override int GetGodsDeckBuilderAlerts() { }

	public override int GetLevelUpPrice(IDeckCard deckCard) { }

	public override int GetLevelUpReward(IDeckCard deckCard) { }

	public override string GetNotCollectedText(string cardName, string cardImage, bool isGod) { }

	public override int GetPromoteAbilityLevel(IDeckCard deckCard, AbilitySlot slot) { }

	public int GetPromotePrice(CardTypes cardType, int rank) { }

	public override int GetPromotePrice(IDeckCard deckCard) { }

	public override int GetPromoteReward(IDeckCard deckCard) { }

	public override int GetPromoteStrength(IDeckCard deckCard) { }

	public override int GetShardCount(string cardName) { }

	public override string GetShardNameText(string cardImage, bool isGod) { }

	public override int GetUnlockPrice(string cardName) { }

	public override bool IsLevelUpAlert(IDeckCard deckCard) { }

	public override bool IsLevelUpNotification(IDeckCard deckCard) { }

	public override bool IsPromoteNotification(IDeckCard deckCard) { }

	[AsyncStateMachine(typeof(<LevelUp>d__33))]
	public override UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token) { }

	public virtual void OnDispose() { }

	private void OnGodsCardChanged(IEventBase eventBase) { }

	private void OnGodsCardsChanged(IEventBase eventBase) { }

	private void OnGodsGlobalStrengthMultiplyChanged(IEventBase eventBase) { }

	private void OnGodsShardsChanged(IEventBase eventBase) { }

	public virtual void OnInitialized() { }

	private void OnResourcesChanged(IEventBase eventBase) { }

	private IDeckCard RefreshCard(IDataModelCard dataDeckCard) { }

	public override void RefreshLevelUpAlerts() { }

	private void RefreshLevelUpAlertsList(List<IDeckCard> readyList, IEnumerable<IDeckCard> sourceList, int topAlertsCount) { }

	[CompilerGenerated]
	public override void remove_OnCardChanged(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public override void remove_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnShardsChanged(Action value) { }

	public override void RequestFoundCardChange(IDeckCard deckCard) { }

	public override void RequestFoundCardChange(CardTypes cardType = -1) { }

}

