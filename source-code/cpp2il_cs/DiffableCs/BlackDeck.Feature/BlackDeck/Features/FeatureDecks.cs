namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureDecks : FeatureBase, IFeatureDecks, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__40_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__53_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__54_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelCardClass, Int32> <>9__78_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelCardClass, Int32> <>9__78_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelCard, String> <>9__78_2; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__83_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__83_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IDataModelCardClass, Int32> <>9__83_2; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IDataModelCardClass, Int32> <>9__83_3; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__83_4; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IDataModelCard, DataModelCard> <>9__90_1; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <ChangeDefenceDeck>b__40_0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <CheckSyncDeck>b__78_0(IDataModelCardClass cardClass) { }

		[NullableContext(0)]
		internal int <CheckSyncDeck>b__78_1(IDataModelCardClass cardClass) { }

		[NullableContext(0)]
		internal string <CheckSyncDeck>b__78_2(IDataModelCard c) { }

		[NullableContext(0)]
		internal IDataModelCard <CreatePlayerDeck>b__83_0(IDeckCard d) { }

		[NullableContext(0)]
		internal IDataModelCard <CreatePlayerDeck>b__83_1(IDeckCard d) { }

		[NullableContext(0)]
		internal int <CreatePlayerDeck>b__83_2(IDataModelCardClass cardClass) { }

		[NullableContext(0)]
		internal int <CreatePlayerDeck>b__83_3(IDataModelCardClass cardClass) { }

		[NullableContext(0)]
		internal string <CreatePlayerDeck>b__83_4(IDeckCard c) { }

		[NullableContext(0)]
		internal DataModelCard <GetDeckCardModels>b__90_1(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <IsAnyCardFoil>b__53_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <IsAnyCardFoil>b__54_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x18

		public <>c__DisplayClass60_0() { }

		[NullableContext(0)]
		internal bool <IsAnyDeckContains>b__0(KeyValuePair<String, IDataModelDeck> deckPair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass76_0
	{
		[Nullable(0)]
		public string deck0; //Field offset: 0x10

		public <>c__DisplayClass76_0() { }

		[NullableContext(0)]
		internal bool <CheckCurrentWarDecks>b__1(KeyValuePair<String, IDataModelDeck> d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		[Nullable(0)]
		public IDataModelCard cachedCard; //Field offset: 0x10

		public <>c__DisplayClass78_0() { }

		[NullableContext(0)]
		internal bool <CheckSyncDeck>b__3(IDataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass80_0
	{
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public NetworkPlayerDeck deck; //Field offset: 0x18

		public <>c__DisplayClass80_0() { }

		[NullableContext(0)]
		internal bool <GetDeckModel>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass84_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass84_0() { }

		[NullableContext(0)]
		internal bool <GetTraitsJson>b__0(IDataModelTrait t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass86_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		[Nullable(0)]
		public IDataModelDeck deckModel; //Field offset: 0x10

		public <>c__DisplayClass87_0() { }

		[NullableContext(0)]
		internal bool <GetDeckLeaderCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_0
	{
		[Nullable(0)]
		public IDataModelDeck deckModel; //Field offset: 0x10

		public <>c__DisplayClass90_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCardModels>b__0(IDataModelCard c) { }

		[NullableContext(0)]
		internal bool <GetDeckCardModels>b__2(IDataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_1
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass90_1() { }

		[NullableContext(0)]
		internal bool <GetDeckCardModels>b__3(IDataModelCard c) { }

	}

	[CompilerGenerated]
	private struct <ChangeDefenceDeck>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public int tab; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ChangeDefendDeckRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ChangeSelectedDeck>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public int tab; //Field offset: 0x20
		public DeckType deckType; //Field offset: 0x24
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ChangeSelectedDeckRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CheckCurrentWarDecks>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultDecksGet>> <>u__1; //Field offset: 0x28
		private Awaiter <>u__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestUpdateDecks> <>u__3; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CopyDeck>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string sourceDeckId; //Field offset: 0x20
		[Nullable(0)]
		public string targetDeckId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<CopyDeckRequest> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CopyGuildWarAttackDeck>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <deckCount>5__2; //Field offset: 0x28
		private int <i>5__3; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EquipUnEquipCard>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string deckSid; //Field offset: 0x18
		public bool isActive; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds; //Field offset: 0x28
		[Nullable(0)]
		public string leaderId; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> allUnitCardIds; //Field offset: 0x38
		public CancellationToken token; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DeckEquipUnEquipRequest> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessSyncDecks>d__73 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetDecksAsync>d__81 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<NetworkPlayerDeck> newDecks; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestUpdateDecks> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SyncDecksAsync>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<NetworkPlayerDeck> <updateDecks>5__2; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultEmpty>> <>u__1; //Field offset: 0x30
		private Awaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<String> OnDeckChanged; //Field offset: 0x10
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x18
	private IFeatureArena _featureArena; //Field offset: 0x20
	private IFeatureTownHall _featureTownHall; //Field offset: 0x28
	private IFeatureGuilds _featureGuilds; //Field offset: 0x30
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x38
	private IFeatureGods _featureGods; //Field offset: 0x40
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x48
	private ILocalization _localization; //Field offset: 0x50
	private DataFeatureDecks _dataFeatureDecks; //Field offset: 0x58
	private DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x60
	private IReadOnlyList<IDeckCard> _targetDeckCards; //Field offset: 0x68
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deck", "cards"})]
	private readonly Dictionary<String, ValueTuple`2<NetworkPlayerDeck, IReadOnlyList`1<IDataModelCard>>> _cacheDecks; //Field offset: 0x70
	private bool _isSetDecks; //Field offset: 0x78
	private bool _dirtyDecks; //Field offset: 0x79
	private DateTime _syncDecksTime; //Field offset: 0x80
	[CompilerGenerated]
	private string <TargetDeckSId>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private string <TargetDeckUniqId>k__BackingField; //Field offset: 0x90

	public override event Action<String> OnDeckChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override int DeckCapacity
	{
		 get { } //Length: 8
	}

	public override int HeroesPoolCount
	{
		 get { } //Length: 28
	}

	public override IReadOnlyList<IDeckCard> TargetDeckCards
	{
		 get { } //Length: 332
		 set { } //Length: 8
	}

	public override string TargetDeckSId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string TargetDeckUniqId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int UnitsPoolCount
	{
		 get { } //Length: 28
	}

	public FeatureDecks() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <CheckCurrentWarDecks>b__76_0(NetworkGuildWarChampion c) { }

	[CompilerGenerated]
	private bool <ProcessSyncDecks>b__73_0() { }

	[CompilerGenerated]
	private bool <ProcessSyncDecks>b__73_1() { }

	[CompilerGenerated]
	private bool <SetDecksAsync>b__81_0() { }

	[CompilerGenerated]
	public override void add_OnDeckChanged(Action<String> value) { }

	private void AddDeckToSync(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, DeckType deckType, string deckTypeString) { }

	[AsyncStateMachine(typeof(<ChangeDefenceDeck>d__40))]
	public override UniTask ChangeDefenceDeck(int tab, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ChangeSelectedDeck>d__41))]
	public override UniTask ChangeSelectedDeck(int tab, DeckType deckType, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CheckCurrentWarDecks>d__76))]
	private UniTask CheckCurrentWarDecks(CancellationToken token) { }

	private void CheckSyncDeck(List<NetworkPlayerDeck> updateDecks, IDataModelDeck deckModel, DeckType deckType, string deckTypeString) { }

	[AsyncStateMachine(typeof(<CopyDeck>d__42))]
	public override UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CopyGuildWarAttackDeck>d__43))]
	public override UniTask CopyGuildWarAttackDeck(CancellationToken token) { }

	private NetworkPlayerDeck CreatePlayerDeck(IDataModelDeck deckModel, DeckType deckType, string deckTypeString) { }

	public override string DeckIdByNumber(int number, DeckType deckType = 0) { }

	public override int DeckNumberByID(string deckId) { }

	public override DeckType DeckTypeByID(string deckId) { }

	[AsyncStateMachine(typeof(<EquipUnEquipCard>d__57))]
	public override UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds, string leaderId, List<String> allUnitCardIds, CancellationToken token) { }

	public override int get_DeckCapacity() { }

	public override int get_HeroesPoolCount() { }

	public override IReadOnlyList<IDeckCard> get_TargetDeckCards() { }

	[CompilerGenerated]
	public override string get_TargetDeckSId() { }

	[CompilerGenerated]
	public override string get_TargetDeckUniqId() { }

	public override int get_UnitsPoolCount() { }

	private string GetCardSkinsJson(List<String> cardIds) { }

	private IReadOnlyList<IDataModelCard> GetDeckCardModels(IDataModelDeck deckModel, DeckType deckType) { }

	private IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deckModel) { }

	public override IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<String> availableCardTags = null) { }

	public override int GetDeckCount(DeckType deckType) { }

	public override string GetDeckDescriptionKey(string deckId, DeckType deckType) { }

	private IReadOnlyList<IDeckCard> GetDeckFull(string deckId, IReadOnlyList<String> availableCardTags = null) { }

	private IReadOnlyList<IDeckCard> GetDeckFull(IDataModelDeck deckModel) { }

	private IDeckCard GetDeckLeaderCard(IDataModelDeck deckModel) { }

	public override IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<String> availableCardTags = null) { }

	private ValueTuple<IDataModelDeck, Boolean> GetDeckModel(NetworkPlayerDeck deck, List<NetworkPlayerDeck> decksSetFrozenDecks, List<ValueTuple`2<NetworkPlayerDeck, String>> setDecks) { }

	public override string GetDeckName(string deckId, bool isSingleDeck = false) { }

	public override string GetDeckNameShort(string deckId, bool isSingleDeck = false) { }

	public override BigNumber GetDeckPower(string deckId) { }

	public override BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards) { }

	public override int GetFreeHeroSlots() { }

	public override int GetFreeUnitsSlots() { }

	public override string GetFrozenDeckName(string deckId, bool isSingleDeck = false) { }

	private string GetTraitsJson(List<String> cardIds) { }

	private void InvokeOnDecksChanged(IEventBase eventBase) { }

	public override bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards) { }

	public override bool IsAnyCardFoil(string deckId) { }

	public override bool IsAnyDeckContains(IDeckCard card) { }

	public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<String> tags) { }

	public override bool IsDeckContains(string deckSid, IDeckCard card) { }

	public override bool IsDeckContainsCard(string deckSid, IDeckCard card) { }

	private void OnArenaChanged(bool _) { }

	private void OnCardChanged(IDeckCard _, bool __) { }

	public virtual void OnDispose() { }

	private void OnGodsCardChanged(IDeckCard card) { }

	private void OnGodsCardsChanged() { }

	private void OnGuildWarsChanged() { }

	public virtual void OnInitialized() { }

	private void OnJoinLeaveGuild() { }

	private void OnTownHallCardClassUpgraded() { }

	private void OnTownHallUpgraded(FractionType _) { }

	[AsyncStateMachine(typeof(<ProcessSyncDecks>d__73))]
	private UniTask ProcessSyncDecks(CancellationToken token) { }

	[CompilerGenerated]
	public override void remove_OnDeckChanged(Action<String> value) { }

	private static int RemoveString(string startValue, string removeValue) { }

	public override void set_TargetDeckCards(IReadOnlyList<IDeckCard> value) { }

	[CompilerGenerated]
	public override void set_TargetDeckSId(string value) { }

	[CompilerGenerated]
	public override void set_TargetDeckUniqId(string value) { }

	private void SetDeck(NetworkPlayerDeck deck, List<ValueTuple`2<IDataModelDeck, String>> decksSetId, List<NetworkPlayerDeck> setFrozenDecks, List<ValueTuple`2<NetworkPlayerDeck, String>> setDecks, DeckType deckType) { }

	public override void SetDecks(IReadOnlyList<NetworkPlayerDeck> newDecks) { }

	[AsyncStateMachine(typeof(<SetDecksAsync>d__81))]
	private UniTask SetDecksAsync(IReadOnlyList<NetworkPlayerDeck> newDecks, CancellationToken token) { }

	private void SetNextSyncDecksTime() { }

	[AsyncStateMachine(typeof(<SyncDecksAsync>d__77))]
	private UniTask SyncDecksAsync(CancellationToken token) { }

	private void SyncDecksNow() { }

}

