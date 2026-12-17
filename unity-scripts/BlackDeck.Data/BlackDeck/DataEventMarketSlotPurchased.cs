namespace BlackDeck;

public class DataEventMarketSlotPurchased : IDataEventMarketSlotPurchased, IDataEventBase, IEventBase
{
	public int SlotId { get; set; }
}
