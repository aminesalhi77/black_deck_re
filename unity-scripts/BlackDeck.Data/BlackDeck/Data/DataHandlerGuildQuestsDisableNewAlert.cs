namespace BlackDeck.Data;

internal sealed class DataHandlerGuildQuestsDisableNewAlert : DataHandlerBase<DataRequestGuildQuestDisableNewAlert, DataResultGuildQuestDisableNewAlert>
{
	protected override bool HandleRequest(DataRequestGuildQuestDisableNewAlert request, IDataRequestContext context)
	{
		return false;
	}
}
