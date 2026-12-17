namespace BlackDeck;

public interface IDataEventCardAscension : IDataEventBase, IEventBase
{
	string CardId { get; }

	IDeckCard OldCard { get; }
}
