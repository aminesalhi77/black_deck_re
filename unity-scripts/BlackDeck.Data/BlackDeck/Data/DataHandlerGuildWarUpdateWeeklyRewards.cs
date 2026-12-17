namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarUpdateWeeklyRewards : DataHandlerBase<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
{
	protected override bool HandleRequest(DataRequestGuildWarUpdateWeeklyRewards request, IDataRequestContext context)
	{
		return false;
	}
}
