using BlackDeck.UI;

namespace BlackDeck;

public interface ICardInfoPopUp
{
	IDeckCard DeckCard { get; }

	CardInfoViewMode ViewMode { get; }
}
