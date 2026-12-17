namespace BlackDeck;

public interface IDataEventDeckCreated : IDataEventBase, IEventBase
{
	string DeckId { get; }

	bool IsGodsDeck { get; }
}
