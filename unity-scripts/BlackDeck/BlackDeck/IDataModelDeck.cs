using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelDeck
{
	IReadOnlyList<string> CardsIds { get; }

	string GetLeaderID { get; }

	string DeckID { get; }
}
