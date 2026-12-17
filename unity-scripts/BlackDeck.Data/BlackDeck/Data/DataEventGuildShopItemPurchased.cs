namespace BlackDeck.Data;

public sealed class DataEventGuildShopItemPurchased : IDataEventGuildShopItemPurchased, IDataEventBase, IEventBase
{
	public string SlotId { get; }

	public int BuyCount { get; }

	public DataEventGuildShopItemPurchased(string slotId, int buyCount)
	{
	}
}
