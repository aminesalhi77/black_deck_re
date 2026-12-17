namespace BlackDeck;

public interface ICommandErrorEvent : IEventBase
{
	bool IsMigrationNotSupport { get; }
}
