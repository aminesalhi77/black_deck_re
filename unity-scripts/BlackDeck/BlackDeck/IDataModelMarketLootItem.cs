namespace BlackDeck;

public interface IDataModelMarketLootItem
{
	string Id { get; }

	IDataModelItem Item { get; }

	int Price { get; }

	bool IsPurchase { get; }
}
