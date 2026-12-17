namespace BlackDeck;

public interface IDataEventGodsCardCollected : IDataEventBase, IEventBase
{
	string CardName { get; }

	SourceData Source { get; }
}
