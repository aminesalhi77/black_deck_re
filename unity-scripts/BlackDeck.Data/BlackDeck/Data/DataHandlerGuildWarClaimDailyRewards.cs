namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarClaimDailyRewards : DataHandlerBase<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
{
	protected override bool HandleRequest(DataRequestGuildWarClaimDailyRewards request, IDataRequestContext context)
	{
		return false;
	}
}
