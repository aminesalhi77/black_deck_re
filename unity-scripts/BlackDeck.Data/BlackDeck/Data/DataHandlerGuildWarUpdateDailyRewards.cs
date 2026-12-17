namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarUpdateDailyRewards : DataHandlerBase<DataRequestGuildWarUpdateDailyRewards, DataResultGuildWarUpdateDailyRewards>
{
	protected override bool HandleRequest(DataRequestGuildWarUpdateDailyRewards request, IDataRequestContext context)
	{
		return false;
	}
}
