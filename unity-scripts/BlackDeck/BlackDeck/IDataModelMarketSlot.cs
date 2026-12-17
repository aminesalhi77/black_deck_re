namespace BlackDeck;

public interface IDataModelMarketSlot
{
	bool IsLock { get; }

	IDataModelMarketLootItem Item { get; }
}
