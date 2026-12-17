namespace BlackDeck.Data;

internal class DataHandlerSetDontShowSacrificeCardSkins : DataHandlerBase<DataRequestSetDontShowSacrificeCardSkins, DataResultSetDontShowSacrificeCardSkins>
{
	protected override bool HandleRequest(DataRequestSetDontShowSacrificeCardSkins request, IDataRequestContext context)
	{
		return false;
	}
}
