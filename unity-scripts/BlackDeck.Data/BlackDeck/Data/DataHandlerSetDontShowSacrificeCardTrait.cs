namespace BlackDeck.Data;

internal class DataHandlerSetDontShowSacrificeCardTrait : DataHandlerBase<DataRequestSetDontShowSacrificeCardTrait, DataResultSetDontShowSacrificeCardTrait>
{
	protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardTrait request, IDataRequestContext context)
	{
		return false;
	}
}
