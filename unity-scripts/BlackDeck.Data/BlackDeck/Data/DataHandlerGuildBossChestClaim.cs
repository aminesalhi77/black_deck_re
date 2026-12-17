namespace BlackDeck.Data;

internal class DataHandlerGuildBossChestClaim : DataHandlerBase<DataRequestGuildBossChestClaim, DataResultGuildBossChestClaim>
{
	protected override bool HandleRequest(DataRequestGuildBossChestClaim request, IDataRequestContext context)
	{
		return false;
	}
}
