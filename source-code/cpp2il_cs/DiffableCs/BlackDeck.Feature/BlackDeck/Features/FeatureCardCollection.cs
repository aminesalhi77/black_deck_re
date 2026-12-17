namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureCardCollection : FeatureBase, IFeatureCardCollection, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, String> <>9__60_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <RemoveNewCardsBadge>b__60_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(0)]
		public IDataModelCard dataDeckCard; //Field offset: 0x10

		public <>c__DisplayClass51_0() { }

		[NullableContext(0)]
		internal bool <CreateDeckCards>b__0(string c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		[NullableContext(0)]
		internal bool <GetDeckIds>b__0(string card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		[Nullable(0)]
		public IDataModelCard dataDeckCard; //Field offset: 0x10

		public <>c__DisplayClass67_0() { }

		[NullableContext(0)]
		internal bool <RefreshCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass68_0
	{
		[Nullable(0)]
		public IDataModelCard playerCard; //Field offset: 0x10

		public <>c__DisplayClass68_0() { }

		[NullableContext(0)]
		internal bool <RefreshCards>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass75_0
	{
		[Nullable(0)]
		public IDeckCard cardData; //Field offset: 0x10

		public <>c__DisplayClass75_0() { }

		[NullableContext(0)]
		internal bool <IsUniqueCardInCollection>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <SetFavoriteCard>d__87 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string cardId; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SetFavoriteCardRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnEquipCardAll>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardCollection <>4__this; //Field offset: 0x18
		public DeckType deckType; //Field offset: 0x20
		[Nullable(0)]
		public string cardId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<UnEquipCardAllRequest> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Utf8PreparedFormat<CardTypes, String> FormatName; //Field offset: 0x0
	private static readonly Utf8PreparedFormat<CardTypes, String> FormatDescription; //Field offset: 0x8
	private static readonly Utf8PreparedFormat<CardTypes, String> FormatStory; //Field offset: 0x10
	[CompilerGenerated]
	private Action<IDeckCard, Boolean> OnCardChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnCardsChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action<String> OnCardDestroyed; //Field offset: 0x20
	private IFeatureDecks _featureDecks; //Field offset: 0x28
	private IFeatureArena _featureArena; //Field offset: 0x30
	private IFeatureGuilds _featureGuilds; //Field offset: 0x38
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x40
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x48
	private IFeatureAlerts _featureAlerts; //Field offset: 0x50
	private ILocalization _localization; //Field offset: 0x58
	private DataFeatureCardCollection _dataFeatureCardCollection; //Field offset: 0x60
	private DataFeatureArena _dataFeatureArena; //Field offset: 0x68
	private readonly Dictionary<String, String> _localizedDescriptionCache; //Field offset: 0x70
	private readonly Dictionary<String, String> _localizedStoryCache; //Field offset: 0x78
	private readonly Dictionary<String, String> _localizedNameCache; //Field offset: 0x80

	public override event Action<IDeckCard, Boolean> OnCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<String> OnCardDestroyed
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

	public override IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 28
	}

	public override int HeroesPoolCount
	{
		 get { } //Length: 28
	}

	public override bool IsHeroesMaxPool
	{
		 get { } //Length: 28
	}

	public override bool IsUnitsMaxPool
	{
		 get { } //Length: 28
	}

	public override int MaxHeroesPoolAmount
	{
		 get { } //Length: 28
	}

	public override int MaxUnitsPoolAmount
	{
		 get { } //Length: 28
	}

	public override int UnitsPoolCount
	{
		 get { } //Length: 28
	}

	private static FeatureCardCollection() { }

	public FeatureCardCollection() { }

	[CompilerGenerated]
	public override void add_OnCardChanged(Action<IDeckCard, Boolean> value) { }

	[CompilerGenerated]
	public override void add_OnCardDestroyed(Action<String> value) { }

	[CompilerGenerated]
	public override void add_OnCardsChanged(Action value) { }

	private void AppendDeck(StringBuilder value, string cardId, string deckSId, IDataModelDeck deck, bool isFrozen) { }

	public override IDeckCard CreateDeckCard(IStageCardsConfig inCard) { }

	public override IDeckCard CreateDeckCard(IDeckCard inCard) { }

	public override IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<Int32> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, BattleTeamType team = 0, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null) { }

	public override IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false) { }

	public override IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected) { }

	public override IDeckCard CreateDeckCardGods(string name, bool isNotCollected, BattleTeamType team = 0) { }

	public override IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null) { }

	public override IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, BattleTeamType team = 1) { }

	public override IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public override IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<String> deadCards, IDataModelArenaPlayer arenaPlayer = null) { }

	public override IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public override IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected) { }

	public override IReadOnlyList<IDeckCard> get_Cards() { }

	public override int get_HeroesPoolCount() { }

	public override bool get_IsHeroesMaxPool() { }

	public override bool get_IsUnitsMaxPool() { }

	public override int get_MaxHeroesPoolAmount() { }

	public override int get_MaxUnitsPoolAmount() { }

	public override int get_UnitsPoolCount() { }

	public override IDeckCard GetCard(string cardId) { }

	public override IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress) { }

	public override string GetCardLocalizedDescription(IDeckCard card) { }

	public override string GetCardLocalizedName(IDeckCard card) { }

	public override string GetCardLocalizedStory(IDeckCard card) { }

	public override IDeckCard GetCardNextAscension(IDeckCard targetCard) { }

	public override IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment) { }

	public override IDeckCard GetCardNextEvolve(IDeckCard targetCard) { }

	public override List<IDeckCard> GetCards(IEnumerable<String> cardIds) { }

	public override List<IDeckCard> GetCards(Predicate<IDeckCard> predicate) { }

	public override IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel) { }

	public override IReadOnlyList<String> GetDeckIds(string cardId) { }

	public override CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled) { }

	public override IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected) { }

	public override IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel) { }

	public override IDeckCard GetGodNextLevelUp(IDeckCard targetCard) { }

	public override IDeckCard GetGodNextRank(IDeckCard targetCard) { }

	public override IDeckCard GetLevelCapCard(IDeckCard targetCard) { }

	public override string GetListDeckWithCard(string cardId) { }

	private IReadOnlyList<Int32> GetMaxAbilityLevels(IDeckCard targetCard) { }

	public override IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel) { }

	public override IExpCard GetResourceCard(ResourceType resourceType, int amount) { }

	private void InvokeOnCardsChanged(IEventBase e) { }

	private void InvokeOnDeckCardChanged(IEventBase e) { }

	public override bool IsCardInAllDeck(string cardId) { }

	public override bool IsCardInDeck(string cardId, DeckType deckType) { }

	private bool IsCardInDungeonFactionsDeck(string cardId) { }

	private bool IsCardInGuildBossDeck(string cardId) { }

	private bool IsCardInGuildWarAttackDeck(string cardId) { }

	public override bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen) { }

	private bool IsCardInGuildWarGodAttackDeck(string cardId) { }

	private bool IsCardInGuildWarGodDefendDeck(string cardId, bool isCheckFrozen) { }

	public override bool IsCardInSimpleDeck(string cardId) { }

	public override bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private IDeckCard RefreshCard(IDataModelCard dataDeckCard) { }

	private void RefreshCards(IReadOnlyList<IDataModelCard> playerCards) { }

	[CompilerGenerated]
	public override void remove_OnCardChanged(Action<IDeckCard, Boolean> value) { }

	[CompilerGenerated]
	public override void remove_OnCardDestroyed(Action<String> value) { }

	[CompilerGenerated]
	public override void remove_OnCardsChanged(Action value) { }

	public override void RemoveNewCardsBadge(IReadOnlyList<IDeckCard> cards = null) { }

	[AsyncStateMachine(typeof(<SetFavoriteCard>d__87))]
	public override UniTask SetFavoriteCard(string cardId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UnEquipCardAll>d__61))]
	public override UniTask UnEquipCardAll(string cardId, DeckType deckType, Action onComplete, CancellationToken token) { }

}

