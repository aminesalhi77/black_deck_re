using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGodsDecks : IFeature
{
	UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, List<string> allCardIds, CancellationToken token);

	IDeckCard GetDeckCard(string cardId);

	IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck);

	IReadOnlyList<IDeckCard> GetDeckCards(string deckId);

	BigNumber GetDeckPower(string deckId);

	IDeckCard GetDeckAltarCard(string deckId);

	List<IDeckCard> GetDeckGodsCards(string deckId);

	bool IsGodsDeck(ConfigEnums.DeckType deckType);

	bool IsGodsDeck(string deckId);

	bool IsDeckComplete(string deckId);

	bool CanUnEquipDefendCard(string cardId);

	UniTask CopyGuildWarGodsAttackDeck(CancellationToken token);
}
