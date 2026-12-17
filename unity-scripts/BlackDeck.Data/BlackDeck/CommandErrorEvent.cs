namespace BlackDeck;

public class CommandErrorEvent : ICommandErrorEvent, IEventBase
{
	public bool IsMigrationNotSupport { get; set; }
}
