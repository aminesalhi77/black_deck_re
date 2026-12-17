namespace BlackDeck.Data;

public class DataEventDeckChanged : IDataEventDeckChanged, IDataEventBase, IEventBase
{
	public string ChangedDeckId { get; }

	public DataEventDeckChanged(string changedDeck)
	{
	}
}
