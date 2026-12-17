using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildBuyShopItem : BaseRequest<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
{
	public string ShopSlotId;

	public int BuyCount;

	[JsonConstructor]
	public DataRequestGuildBuyShopItem()
	{
	}

	public DataRequestGuildBuyShopItem(string shopSlotId, int buyCount)
	{
	}
}
