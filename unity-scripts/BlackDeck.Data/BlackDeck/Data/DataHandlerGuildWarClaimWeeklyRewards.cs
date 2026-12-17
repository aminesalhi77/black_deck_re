namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarClaimWeeklyRewards : DataHandlerBase<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
{
	protected override bool HandleRequest(DataRequestGuildWarClaimWeeklyRewards request, IDataRequestContext context)
	{
		return false;
	}
}
