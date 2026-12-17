namespace BlackDeck;

public interface IDataEventPlayerNameChanged : IDataEventBase, IEventBase
{
	string OldName { get; }

	string NewName { get; }
}
