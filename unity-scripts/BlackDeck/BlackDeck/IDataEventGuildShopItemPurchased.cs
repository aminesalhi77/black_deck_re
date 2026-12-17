namespace BlackDeck;

public interface IDataEventGuildShopItemPurchased : IDataEventBase, IEventBase
{
	string SlotId { get; }

	int BuyCount { get; }
}
