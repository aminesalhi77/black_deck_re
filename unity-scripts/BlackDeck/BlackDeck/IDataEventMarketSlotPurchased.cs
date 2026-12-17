namespace BlackDeck;

public interface IDataEventMarketSlotPurchased : IDataEventBase, IEventBase
{
	int SlotId { get; }
}
