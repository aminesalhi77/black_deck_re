namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildBuyShopItem : BaseRequest<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
{
	public string ShopSlotId; //Field offset: 0x48
	public int BuyCount; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildBuyShopItem() { }

	public DataRequestGuildBuyShopItem(string shopSlotId, int buyCount) { }

}

