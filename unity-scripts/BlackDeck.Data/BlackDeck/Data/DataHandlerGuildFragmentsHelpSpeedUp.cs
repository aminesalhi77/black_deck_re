namespace BlackDeck.Data;

internal class DataHandlerGuildFragmentsHelpSpeedUp : DataHandlerBase<DataRequestGuildFragmentsHelpSpeedUp, DataResultGuildFragmentsHelpSpeedUp>
{
	protected override bool HandleRequest(DataRequestGuildFragmentsHelpSpeedUp request, IDataRequestContext context)
	{
		return false;
	}
}
