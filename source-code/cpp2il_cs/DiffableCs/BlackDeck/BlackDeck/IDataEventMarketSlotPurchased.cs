namespace BlackDeck;

public interface IDataEventMarketSlotPurchased : IDataEventBase, IEventBase
{

	public int SlotId
	{
		 get { } //Length: 0
	}

	public int get_SlotId() { }

}

