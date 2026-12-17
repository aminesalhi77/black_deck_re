namespace BlackDeck;

public class DataEventMarketLootRefresh : IDataEventMarketLootRefresh, IDataEventBase, IEventBase
{
	public bool IsBuy { get; set; }

	public int TimeToFree { get; set; }
}
