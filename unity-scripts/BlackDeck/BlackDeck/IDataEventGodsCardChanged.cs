namespace BlackDeck;

public interface IDataEventGodsCardChanged : IDataEventBase, IEventBase
{
	IDataModelCard Card { get; }
}
