namespace BlackDeck;

public interface IDataEventGuildShopItemPurchased : IDataEventBase, IEventBase
{

	public int BuyCount
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string SlotId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_BuyCount() { }

	[NullableContext(1)]
	public string get_SlotId() { }

}

