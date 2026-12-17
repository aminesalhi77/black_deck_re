namespace BlackDeck.Data;

internal class DataHandlerGuildFragmentsSend : DataHandlerBase<DataRequestGuildFragmentsSend, DataResultGuildFragmentsSend>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsSend request, IDataRequestContext context)
	{
		return false;
	}
}
