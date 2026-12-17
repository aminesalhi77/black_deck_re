namespace BlackDeck.Data;

internal class DataHandlerGuildFragmentsHelpClear : DataHandlerBase<DataRequestGuildFragmentsHelpClear, DataResultGuildFragmentsHelpClear>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsHelpClear request, IDataRequestContext context)
	{
		return false;
	}
}
