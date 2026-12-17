namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardCollection : IFeature
{

	public event Action<IDeckCard, Boolean> OnCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnCardDestroyed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnCardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 0
	}

	public int HeroesPoolCount
	{
		 get { } //Length: 0
	}

	public bool IsHeroesMaxPool
	{
		 get { } //Length: 0
	}

	public bool IsUnitsMaxPool
	{
		 get { } //Length: 0
	}

	public int MaxHeroesPoolAmount
	{
		 get { } //Length: 0
	}

	public int MaxUnitsPoolAmount
	{
		 get { } //Length: 0
	}

	public int UnitsPoolCount
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardChanged(Action<IDeckCard, Boolean> value) { }

	[CompilerGenerated]
	public void add_OnCardDestroyed(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnCardsChanged(Action value) { }

	public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false) { }

	public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<Int32> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, BattleTeamType team = 1, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null) { }

	public IDeckCard CreateDeckCard(IDeckCard inCard) { }

	public IDeckCard CreateDeckCard(IStageCardsConfig inCard) { }

	public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, BattleTeamType team = 0) { }

	public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected) { }

	public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null) { }

	public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, BattleTeamType team = 1) { }

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<String> deadCards, IDataModelArenaPlayer arenaPlayer = null) { }

	public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected) { }

	public IReadOnlyList<IDeckCard> get_Cards() { }

	public int get_HeroesPoolCount() { }

	public bool get_IsHeroesMaxPool() { }

	public bool get_IsUnitsMaxPool() { }

	public int get_MaxHeroesPoolAmount() { }

	public int get_MaxUnitsPoolAmount() { }

	public int get_UnitsPoolCount() { }

	public IDeckCard GetCard(string cardId) { }

	public IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress) { }

	public string GetCardLocalizedDescription(IDeckCard card) { }

	public string GetCardLocalizedName(IDeckCard card) { }

	public string GetCardLocalizedStory(IDeckCard card) { }

	public IDeckCard GetCardNextAscension(IDeckCard targetCard) { }

	public IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment) { }

	public IDeckCard GetCardNextEvolve(IDeckCard targetCard) { }

	public List<IDeckCard> GetCards(Predicate<IDeckCard> predicate) { }

	public List<IDeckCard> GetCards(IEnumerable<String> cardIds) { }

	public IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel) { }

	public IReadOnlyList<String> GetDeckIds(string cardId) { }

	public CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled) { }

	public IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected) { }

	public IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel) { }

	public IDeckCard GetGodNextLevelUp(IDeckCard targetCard) { }

	public IDeckCard GetGodNextRank(IDeckCard targetCard) { }

	public IDeckCard GetLevelCapCard(IDeckCard targetCard) { }

	public string GetListDeckWithCard(string cardId) { }

	public IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel) { }

	public IExpCard GetResourceCard(ResourceType resourceType, int amount) { }

	public bool IsCardInAllDeck(string cardId) { }

	public bool IsCardInDeck(string cardId, DeckType deckType) { }

	public bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen) { }

	public bool IsCardInSimpleDeck(string cardId) { }

	public bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards) { }

	[CompilerGenerated]
	public void remove_OnCardChanged(Action<IDeckCard, Boolean> value) { }

	[CompilerGenerated]
	public void remove_OnCardDestroyed(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnCardsChanged(Action value) { }

	public void RemoveNewCardsBadge(IReadOnlyList<IDeckCard> cards = null) { }

	public UniTask SetFavoriteCard(string cardId, CancellationToken token) { }

	public UniTask UnEquipCardAll(string cardId, DeckType deckType, Action onComplete, CancellationToken token) { }

}

