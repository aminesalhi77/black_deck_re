namespace BlackDeck.Data;

public class DataEventGodsCardChanged : IDataEventGodsCardChanged, IDataEventBase, IEventBase
{
	public IDataModelCard Card { get; }

	public DataEventGodsCardChanged(IDataModelCard card)
	{
	}
}
