namespace BlackDeck.Data;

internal sealed class DataHandlerGuildLevelUp : DataHandlerBase<DataRequestGuildLevelUp, DataResultGuildLevelUp>
{
	protected override bool HandleRequest(DataRequestGuildLevelUp request, IDataRequestContext context)
	{
		return false;
	}
}
