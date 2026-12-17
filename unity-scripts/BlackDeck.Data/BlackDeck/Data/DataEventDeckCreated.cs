namespace BlackDeck.Data;

public sealed class DataEventDeckCreated : IDataEventDeckCreated, IDataEventBase, IEventBase
{
	public string DeckId { get; }

	public bool IsGodsDeck { get; }

	public DataEventDeckCreated(bool isGodsDeck, string deckId)
	{
	}
}
