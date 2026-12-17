namespace BlackDeck.Data;

internal sealed class DataHandlerGuildShopUpdate : DataHandlerBase<DataRequestGuildShopUpdate, DataResultGuildShopUpdate>
{
	protected override bool HandleRequest(DataRequestGuildShopUpdate request, IDataRequestContext context)
	{
		return false;
	}
}
