namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGodsDecks : IFeature
{

	public bool CanUnEquipDefendCard(string cardId) { }

	public UniTask CopyGuildWarGodsAttackDeck(CancellationToken token) { }

	public UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List`1<String>> changedCardIds, List<String> allCardIds, CancellationToken token) { }

	public IDeckCard GetDeckAltarCard(string deckId) { }

	public IDeckCard GetDeckCard(string cardId) { }

	public IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck) { }

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId) { }

	public List<IDeckCard> GetDeckGodsCards(string deckId) { }

	public BigNumber GetDeckPower(string deckId) { }

	public bool IsDeckComplete(string deckId) { }

	public bool IsGodsDeck(DeckType deckType) { }

	public bool IsGodsDeck(string deckId) { }

}

