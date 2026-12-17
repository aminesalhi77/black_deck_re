namespace BlackDeck.Data;

internal class DataHandlerGuildSaveRoleInPlayer : DataHandlerBase<DataRequestGuildSaveRoleInPlayer, DataResultGuildSaveRoleInPlayer>
{
	protected override bool HandleRequest(DataRequestGuildSaveRoleInPlayer request, IDataRequestContext context)
	{
		return false;
	}
}
