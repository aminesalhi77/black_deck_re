namespace BlackDeck.Data;

internal class DataHandlerDungeonDisableAlert : DataHandlerBase<DataRequestDungeonDisableAlert, DataResultDungeonDisableAlert>
{
	protected override bool HandleRequest(DataRequestDungeonDisableAlert request, IDataRequestContext context)
	{
		return false;
	}
}
