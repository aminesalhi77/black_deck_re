using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureDecks : IFeature
{
	int DeckCapacity { get; }

	int UnitsPoolCount { get; }

	int HeroesPoolCount { get; }

	IReadOnlyList<IDeckCard> TargetDeckCards { get; set; }

	string TargetDeckSId { get; set; }

	string TargetDeckUniqId { get; set; }

	event Action<string> OnDeckChanged;

	int GetDeckCount(ConfigEnums.DeckType deckType);

	UniTask ChangeDefenceDeck(int tab, CancellationToken token);

	UniTask ChangeSelectedDeck(int tab, ConfigEnums.DeckType deckType, CancellationToken token);

	UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token);

	UniTask CopyGuildWarAttackDeck(CancellationToken token);

	string DeckIdByNumber(int number, ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck);

	int DeckNumberByID(string deckId);

	ConfigEnums.DeckType DeckTypeByID(string deckId);

	string GetDeckNameShort(string deckId, bool isSingleDeck = false);

	string GetDeckName(string deckId, bool isSingleDeck = false);

	string GetFrozenDeckName(string deckId, bool isSingleDeck = false);

	string GetDeckDescriptionKey(string deckId, ConfigEnums.DeckType deckType);

	IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTag = null);

	IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTag = null);

	bool IsAnyCardFoil(string deckId);

	bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards);

	BigNumber GetDeckPower(string deckId);

	BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards);

	UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, string leaderId, List<string> allUnitCardIds, CancellationToken token);

	bool IsDeckContainsCard(string deckSid, IDeckCard card);

	bool IsDeckContains(string deckSid, IDeckCard card);

	bool IsAnyDeckContains(IDeckCard card);

	int GetFreeUnitsSlots();

	int GetFreeHeroSlots();

	void SetDecks(IReadOnlyList<NetworkPlayerDeck> validationDataDecks);
}
