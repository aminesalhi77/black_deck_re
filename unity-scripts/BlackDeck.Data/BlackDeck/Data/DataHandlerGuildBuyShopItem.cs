namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBuyShopItem : DataHandlerBase<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
{
	protected override bool HandleRequest(DataRequestGuildBuyShopItem request, IDataRequestContext context)
	{
		return false;
	}
}
