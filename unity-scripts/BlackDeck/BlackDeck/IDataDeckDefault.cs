using System.Collections.Generic;

namespace BlackDeck;

public interface IDataDeckDefault
{
	string DeckId { get; }

	IReadOnlyList<string> StartCards { get; }

	string LeaderId { get; }
}
