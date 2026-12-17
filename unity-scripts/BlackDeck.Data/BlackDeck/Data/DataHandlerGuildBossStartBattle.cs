namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossStartBattle : DataHandlerBase<DataRequestGuildBossStartBattle, DataResultGuildBossStartBattle>
{
	protected override bool HandleRequest(DataRequestGuildBossStartBattle request, IDataRequestContext context)
	{
		return false;
	}
}
