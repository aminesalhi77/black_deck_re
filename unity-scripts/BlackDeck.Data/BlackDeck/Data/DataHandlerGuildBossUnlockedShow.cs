namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossUnlockedShow : DataHandlerBase<DataRequestGuildBossUnlockedShow, DataResultGuildBossUnlockedShow>
{
	protected override bool HandleRequest(DataRequestGuildBossUnlockedShow request, IDataRequestContext context)
	{
		return false;
	}
}
