namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureDecks : IFeature
{

	public event Action<String> OnDeckChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int DeckCapacity
	{
		 get { } //Length: 0
	}

	public int HeroesPoolCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDeckCard> TargetDeckCards
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string TargetDeckSId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string TargetDeckUniqId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int UnitsPoolCount
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnDeckChanged(Action<String> value) { }

	public UniTask ChangeDefenceDeck(int tab, CancellationToken token) { }

	public UniTask ChangeSelectedDeck(int tab, DeckType deckType, CancellationToken token) { }

	public UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token) { }

	public UniTask CopyGuildWarAttackDeck(CancellationToken token) { }

	public string DeckIdByNumber(int number, DeckType deckType = 0) { }

	public int DeckNumberByID(string deckId) { }

	public DeckType DeckTypeByID(string deckId) { }

	public UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds, string leaderId, List<String> allUnitCardIds, CancellationToken token) { }

	public int get_DeckCapacity() { }

	public int get_HeroesPoolCount() { }

	public IReadOnlyList<IDeckCard> get_TargetDeckCards() { }

	public string get_TargetDeckSId() { }

	public string get_TargetDeckUniqId() { }

	public int get_UnitsPoolCount() { }

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<String> availableCardTag = null) { }

	public int GetDeckCount(DeckType deckType) { }

	public string GetDeckDescriptionKey(string deckId, DeckType deckType) { }

	public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<String> availableCardTag = null) { }

	public string GetDeckName(string deckId, bool isSingleDeck = false) { }

	public string GetDeckNameShort(string deckId, bool isSingleDeck = false) { }

	public BigNumber GetDeckPower(string deckId) { }

	public BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards) { }

	public int GetFreeHeroSlots() { }

	public int GetFreeUnitsSlots() { }

	public string GetFrozenDeckName(string deckId, bool isSingleDeck = false) { }

	public bool IsAnyCardFoil(string deckId) { }

	public bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards) { }

	public bool IsAnyDeckContains(IDeckCard card) { }

	public bool IsDeckContains(string deckSid, IDeckCard card) { }

	public bool IsDeckContainsCard(string deckSid, IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnDeckChanged(Action<String> value) { }

	public void set_TargetDeckCards(IReadOnlyList<IDeckCard> value) { }

	public void set_TargetDeckSId(string value) { }

	public void set_TargetDeckUniqId(string value) { }

	public void SetDecks(IReadOnlyList<NetworkPlayerDeck> validationDataDecks) { }

}

