namespace BlackDeck;

public interface IDataEventMarketItemPurchased : IDataEventBase, IEventBase
{
	ConfigEnums.ResourceType SpendResource { get; }

	int SpendAmount { get; }

	IDataModelItem BuyItem { get; }
}
