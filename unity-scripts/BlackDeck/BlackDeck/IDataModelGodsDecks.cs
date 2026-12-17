using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGodsDecks
{
	IReadOnlyDictionary<string, IDataModelDeck> Decks { get; }

	bool HasDeck(string deckName);

	IDataModelDeck GetDeck(string deckName);
}
