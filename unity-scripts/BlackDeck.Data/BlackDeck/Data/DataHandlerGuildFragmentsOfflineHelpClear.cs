namespace BlackDeck.Data;

internal sealed class DataHandlerGuildFragmentsOfflineHelpClear : DataHandlerBase<DataRequestGuildFragmentsOfflineHelpClear, DataResultGuildFragmentsOfflineHelpClear>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsOfflineHelpClear request, IDataRequestContext context)
	{
		return false;
	}
}
