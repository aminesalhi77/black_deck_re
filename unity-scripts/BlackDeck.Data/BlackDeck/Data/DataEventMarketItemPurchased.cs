namespace BlackDeck.Data;

public class DataEventMarketItemPurchased : IDataEventMarketItemPurchased, IDataEventBase, IEventBase
{
	public ConfigEnums.ResourceType SpendResource { get; }

	public int SpendAmount { get; }

	public IDataModelItem BuyItem { get; }

	public DataEventMarketItemPurchased(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItem)
	{
	}
}
