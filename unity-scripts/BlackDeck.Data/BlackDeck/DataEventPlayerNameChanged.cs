namespace BlackDeck;

public class DataEventPlayerNameChanged : IDataEventPlayerNameChanged, IDataEventBase, IEventBase
{
	public string OldName { get; set; }

	public string NewName { get; set; }
}
