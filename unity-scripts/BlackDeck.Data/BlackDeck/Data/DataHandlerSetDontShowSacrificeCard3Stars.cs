namespace BlackDeck.Data;

internal class DataHandlerSetDontShowSacrificeCard3Stars : DataHandlerBase<DataRequestSetDontShowSacrificeCard3Stars, DataResultSetDontShowSacrificeCard3Stars>
{
	protected override bool HandleRequest(DataRequestSetDontShowSacrificeCard3Stars request, IDataRequestContext context)
	{
		return false;
	}
}
