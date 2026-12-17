using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelDecks
{
	IReadOnlyDictionary<string, IDataModelDeck> Decks { get; }

	IReadOnlyDictionary<string, IDataModelDeck> FrozenDecks { get; }

	string SelectedDeck { get; }

	string DefendDeck { get; }

	string SelectedGuildBossDeck { get; }

	string SelectedGuildWarAttackDeck { get; }

	string SelectedGuildWarDefendDeck { get; }

	string SelectedGuildWarGodsAttackDeck { get; }

	bool HasDeck(string deckName);

	IDataModelDeck GetDeck(string deckName);

	IDataModelDeck GetFrozenDeck(string deckName);

	int GetSelectedDeckIndex(ConfigEnums.DeckType deckType);

	string GetSelectedDeck(ConfigEnums.DeckType deckType);
}
