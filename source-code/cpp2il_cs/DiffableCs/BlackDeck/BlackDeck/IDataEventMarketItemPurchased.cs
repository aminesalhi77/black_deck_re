namespace BlackDeck;

public interface IDataEventMarketItemPurchased : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IDataModelItem BuyItem
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int SpendAmount
	{
		 get { } //Length: 0
	}

	public ResourceType SpendResource
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IDataModelItem get_BuyItem() { }

	public int get_SpendAmount() { }

	public ResourceType get_SpendResource() { }

}

