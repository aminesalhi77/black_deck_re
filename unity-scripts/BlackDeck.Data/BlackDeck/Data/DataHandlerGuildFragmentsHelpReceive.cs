namespace BlackDeck.Data;

internal class DataHandlerGuildFragmentsHelpReceive : DataHandlerBase<DataRequestGuildFragmentsHelpReceive, DataResultGuildFragmentsHelpReceive>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsHelpReceive request, IDataRequestContext context)
	{
		return false;
	}
}
