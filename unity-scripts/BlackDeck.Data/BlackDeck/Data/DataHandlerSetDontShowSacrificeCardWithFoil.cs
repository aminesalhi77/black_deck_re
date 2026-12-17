namespace BlackDeck.Data;

internal class DataHandlerSetDontShowSacrificeCardWithFoil : DataHandlerBase<DataRequestSetDontShowSacrificeCardWithFoil, DataResultSetDontShowSacrificeCardWithFoil>
{
	protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardWithFoil request, IDataRequestContext context)
	{
		return false;
	}
}
