namespace BlackDeck.Data;

public class DataEventLuckyBoardTriggered : IDataEventLuckyBoardTriggered, IDataEventBase, IEventBase
{
	public string PackId { get; }

	public DataEventLuckyBoardTriggered(string packId)
	{
	}
}
