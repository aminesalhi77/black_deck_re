namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
[UsedImplicitly]
public class FeatureGodsDecks : FeatureBase, IFeatureGodsDecks, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__9_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__12_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__12_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__13_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CanUnEquipDefendCard>b__13_1(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <GetDeckPower>b__9_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <IsDeckComplete>b__12_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <IsDeckComplete>b__12_1(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal bool <CanUnEquipDefendCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public IDataModelDeck deck; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GetDeckAltarCard>b__0(IDeckCard altar) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		[Nullable(0)]
		public IDeckCard altar; //Field offset: 0x10

		public <>c__DisplayClass7_1() { }

		[NullableContext(0)]
		internal bool <GetDeckAltarCard>b__1(string deckCardsId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public IDataModelDeck deck; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetDeckGodsCards>b__0(IDeckCard altar) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		[Nullable(0)]
		public IDeckCard altar; //Field offset: 0x10

		public <>c__DisplayClass8_1() { }

		[NullableContext(0)]
		internal bool <GetDeckGodsCards>b__1(string deckCardsId) { }

	}

	[CompilerGenerated]
	private struct <CopyDeck>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGodsDecks <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string sourceDeckId; //Field offset: 0x20
		[Nullable(0)]
		public string targetDeckId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestCopyGodsDeck> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CopyGuildWarGodsAttackDeck>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureGodsDecks <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private int <deckCount>5__2; //Field offset: 0x28
		private int <i>5__3; //Field offset: 0x2C
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EquipUnEquipCard>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string deckSid; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> allCardIds; //Field offset: 0x28
		[Nullable(0)]
		public FeatureGodsDecks <>4__this; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<GodsDeckEquipUnEquipRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureGods _featureGods; //Field offset: 0x10
	private IFeatureDecks _featureDecks; //Field offset: 0x18

	public FeatureGodsDecks() { }

	public override bool CanUnEquipDefendCard(string cardId) { }

	[AsyncStateMachine(typeof(<CopyDeck>d__15))]
	private UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<CopyGuildWarGodsAttackDeck>d__14))]
	public override UniTask CopyGuildWarGodsAttackDeck(CancellationToken token) { }

	[AsyncStateMachine(typeof(<EquipUnEquipCard>d__3))]
	public override UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds, List<String> allCardIds, CancellationToken token) { }

	public override IDeckCard GetDeckAltarCard(string deckId) { }

	public override IDeckCard GetDeckCard(string cardId) { }

	public override IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck) { }

	public override IReadOnlyList<IDeckCard> GetDeckCards(string deckId) { }

	public override List<IDeckCard> GetDeckGodsCards(string deckId) { }

	public override BigNumber GetDeckPower(string deckId) { }

	public override bool IsDeckComplete(string deckId) { }

	public override bool IsGodsDeck(DeckType deckType) { }

	public override bool IsGodsDeck(string deckId) { }

	public virtual void OnInitialized() { }

}

