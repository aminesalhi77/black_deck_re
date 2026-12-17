namespace BlackDeck;

public interface IDataEventDeckChanged : IDataEventBase, IEventBase
{
	string ChangedDeckId { get; }
}
