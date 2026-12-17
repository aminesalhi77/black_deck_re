namespace BlackDeck;

public interface IDataEventMarketLootRefresh : IDataEventBase, IEventBase
{
	bool IsBuy { get; }

	int TimeToFree { get; }
}
