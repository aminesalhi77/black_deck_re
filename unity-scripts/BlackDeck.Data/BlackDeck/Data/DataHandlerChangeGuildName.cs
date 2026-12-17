namespace BlackDeck.Data;

internal class DataHandlerChangeGuildName : DataHandlerBase<DataRequestChangeGuildName, DataResultChangeGuildName>
{
	protected override bool HandleRequest(DataRequestChangeGuildName request, IDataRequestContext context)
	{
		return false;
	}
}
