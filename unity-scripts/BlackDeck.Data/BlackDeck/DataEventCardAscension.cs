namespace BlackDeck;

public sealed class DataEventCardAscension : IDataEventCardAscension, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public IDeckCard OldCard { get; }

	public DataEventCardAscension(string cardId, IDeckCard oldCard)
	{
	}
}
