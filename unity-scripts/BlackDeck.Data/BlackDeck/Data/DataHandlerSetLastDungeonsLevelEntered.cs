namespace BlackDeck.Data;

internal class DataHandlerSetLastDungeonsLevelEntered : DataHandlerBase<DataRequestSetLastDungeonsLevelEntered, DataResultSetLastDungeonsLevelEntered>
{
	protected override bool HandleRequest(DataRequestSetLastDungeonsLevelEntered request, IDataRequestContext context)
	{
		return false;
	}
}
