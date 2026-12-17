namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureAutoEquipDeck : FeatureBase, IFeatureAutoEquipDeck, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__32_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__35_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <AutoEquipDeck>b__31_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <RemoveIsNewFromCards>b__32_0(IDeckCard card) { }

		[NullableContext(0)]
		internal string <UndoAutoEquipDeck>b__35_0(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> availableTags; //Field offset: 0x10
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x18
		public DeckType deckType; //Field offset: 0x20

		public <>c__DisplayClass24_0() { }

		[NullableContext(0)]
		internal bool <GetFreeCards>b__0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <GetFreeCards>b__1(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <GetFreeCards>b__2(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <GetFreeCards>b__3(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public CardTypes leaderCardType; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <HasNoLeaderCard>b__0(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public CardTypes acolyteCardType; //Field offset: 0x10
		public CardTypes leaderCardType; //Field offset: 0x14
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		[NullableContext(0)]
		internal bool <HasNoPowerfulCards>b__0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <HasNoPowerfulCards>b__1(IDeckCard card) { }

		[NullableContext(0)]
		internal int <HasNoPowerfulCards>b__2(IDeckCard card) { }

		[NullableContext(0)]
		internal int <HasNoPowerfulCards>b__3(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public CardTypes acolyteCardType; //Field offset: 0x10
		public CardTypes leaderCardType; //Field offset: 0x14

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <HasAlertState>b__0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <HasAlertState>b__1(IDeckCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public CardTypes leaderCardType; //Field offset: 0x10
		public CardTypes acolyteCardType; //Field offset: 0x14

		public <>c__DisplayClass30_0() { }

		[NullableContext(0)]
		internal bool <CalculateDeckState>b__0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CalculateDeckState>b__1(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CalculateDeckState>b__2(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <CalculateDeckState>b__3(IDeckCard card) { }

	}

	[CompilerGenerated]
	private struct <AutoEquipDeck>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string deckId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> availableTags; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private DeckType <deckType>5__2; //Field offset: 0x38
		private bool <isGodsDeck>5__3; //Field offset: 0x3C
		[Nullable(0)]
		private DeckState <deckState>5__4; //Field offset: 0x40
		[Nullable(0)]
		private List<IDeckCard> <allNextCards>5__5; //Field offset: 0x48
		[Nullable(0)]
		private List<String> <allNextCardIds>5__6; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AutoEquipEquipments>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isGodsDeck; //Field offset: 0x18
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> cardIds; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UndoAutoEquipDeck>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string deckId; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private DeckState <deckState>5__2; //Field offset: 0x30
		[Nullable(0)]
		private List<String> <allNextCardIds>5__3; //Field offset: 0x38
		private DeckType <deckType>5__4; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UndoAutoEquipEquipments>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public bool isGodsDeck; //Field offset: 0x18
		[Nullable(0)]
		public FeatureAutoEquipDeck <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> cardIds; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	private class DeckState
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(0)]
			public static Func<IDeckCard, String> <>9__9_0; //Field offset: 0x8
			[Nullable(0)]
			public static Func<IDeckCard, String> <>9__9_1; //Field offset: 0x10
			[Nullable(0)]
			public static Func<IDeckCard, String> <>9__9_2; //Field offset: 0x18

			private static <>c() { }

			public <>c() { }

			[NullableContext(0)]
			internal string <GetDiff>b__9_0(IDeckCard card) { }

			[NullableContext(0)]
			internal string <GetDiff>b__9_1(IDeckCard card) { }

			[NullableContext(0)]
			internal string <GetDiff>b__9_2(IDeckCard card) { }

		}

		public bool IsGodsDeck; //Field offset: 0x10
		[Nullable(2)]
		public IDeckCard PreviousLeaderCard; //Field offset: 0x18
		public IReadOnlyList<IDeckCard> PreviousAcolyteCards; //Field offset: 0x20
		[Nullable(2)]
		public IDeckCard NextLeaderCard; //Field offset: 0x28
		public IReadOnlyList<IDeckCard> NextAcolyteCards; //Field offset: 0x30

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"changedCardsMap", "allAcoluteCardsIds"})]
		public ValueTuple<Dictionary`2<DeckCardEquipUnEquip, List`1<String>>, List`1<String>> DiffNextCardsIds
		{
			 get { } //Length: 12
		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"changedCardsMap", "allAcoluteCardsIds"})]
		public ValueTuple<Dictionary`2<DeckCardEquipUnEquip, List`1<String>>, List`1<String>> DiffPreviousCardsIds
		{
			 get { } //Length: 12
		}

		public DeckState() { }

		public ValueTuple<Dictionary`2<DeckCardEquipUnEquip, List`1<String>>, List`1<String>> get_DiffNextCardsIds() { }

		public ValueTuple<Dictionary`2<DeckCardEquipUnEquip, List`1<String>>, List`1<String>> get_DiffPreviousCardsIds() { }

		private ValueTuple<Dictionary`2<DeckCardEquipUnEquip, List`1<String>>, List`1<String>> GetDiff(IDeckCard previousLeaderCard, IReadOnlyList<IDeckCard> previousAcolyteCards, IDeckCard nextLeaderCard, IReadOnlyList<IDeckCard> nextAcolyteCards) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> OnAutoEquipDeck; //Field offset: 0x10
	private IFeatureDecks _featureDecks; //Field offset: 0x18
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x20
	private IFeatureApplication _featureApplication; //Field offset: 0x28
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x30
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x38
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x40
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x48
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x50
	private IFeatureGods _featureGods; //Field offset: 0x58
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x60
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x68
	private readonly Dictionary<String, DeckState> _decksState; //Field offset: 0x70

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event Action<String> OnAutoEquipDeck
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureAutoEquipDeck() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UndoAutoEquipEquipments>b__38_0(string cardId) { }

	[CompilerGenerated]
	public override void add_OnAutoEquipDeck(Action<String> value) { }

	[AsyncStateMachine(typeof(<AutoEquipDeck>d__31))]
	public override UniTask AutoEquipDeck(string deckId, IReadOnlyList<String> availableTags, CancellationToken token) { }

	[AsyncStateMachine(typeof(<AutoEquipEquipments>d__34))]
	private UniTask AutoEquipEquipments(IReadOnlyList<String> cardIds, bool isGodsDeck, CancellationToken token) { }

	private DeckState CalculateDeckState(IDeckCard previousLeaderCard, IReadOnlyList<IDeckCard> previousUnitCards, IEnumerable<IDeckCard> freeCards, bool isGod) { }

	private IReadOnlyList<IDeckCard> GetAcolyteCards(string deckId, bool isGodsDeck) { }

	private CardTypes GetAcolyteType(bool isGodsDeck) { }

	public override AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<String> availableTags) { }

	[NullableContext(2)]
	private BigNumber GetCardPower(IDeckCard card) { }

	private int GetDeckCapacity(bool isGodsDeck) { }

	private IEnumerable<IDeckCard> GetFreeCards(DeckType deckType, IReadOnlyList<String> availableTags) { }

	private IDeckCard GetLeaderCard(string deckId, bool isGodsDeck) { }

	private CardTypes GetLeaderType(bool isGodsDeck) { }

	private bool HasAlertState(IDeckCard leaderCard, IReadOnlyCollection<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod) { }

	private bool HasNoLeaderCard(IDeckCard leaderCard, IEnumerable<IDeckCard> freeCards, bool isGod) { }

	private bool HasNoPowerfulCards(IDeckCard leaderCard, IReadOnlyList<IDeckCard> acolyteCards, IEnumerable<IDeckCard> freeCards, bool isGod) { }

	private List<String> MergeAllGodsCards(string altar, List<String> gods) { }

	private void OnCardChangedHandler(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnAutoEquipDeck(Action<String> value) { }

	private void RemoveIsNewFromCards(IEnumerable<IDeckCard> allCardsIds, bool isGodsDeck) { }

	public override void ResetAllDecks() { }

	public override void ResetDeck(string deckId) { }

	private void SendAutoEquipEvent(string deckId, DeckType deckType, DeckState deckState) { }

	private void SendUndoAutoEquipEvent(string deckId, DeckType deckType, DeckState deckState) { }

	[AsyncStateMachine(typeof(<UndoAutoEquipDeck>d__35))]
	public override UniTask UndoAutoEquipDeck(string deckId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UndoAutoEquipEquipments>d__38))]
	private UniTask UndoAutoEquipEquipments(IEnumerable<String> cardIds, bool isGodsDeck, CancellationToken token) { }

}

