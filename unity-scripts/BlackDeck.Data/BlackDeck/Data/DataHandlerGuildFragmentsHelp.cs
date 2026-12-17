namespace BlackDeck.Data;

internal class DataHandlerGuildFragmentsHelp : DataHandlerBase<DataRequestGuildFragmentsHelp, DataResultGuildFragmentsHelp>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsHelp request, IDataRequestContext context)
	{
		return false;
	}
}
