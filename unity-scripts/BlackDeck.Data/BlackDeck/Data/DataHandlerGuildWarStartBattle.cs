namespace BlackDeck.Data;

internal sealed class DataHandlerGuildWarStartBattle : DataHandlerBase<DataRequestGuildWarStartBattle, DataResultGuildWarStartBattle>
{
	protected override bool HandleRequest(DataRequestGuildWarStartBattle request, IDataRequestContext context)
	{
		return false;
	}
}
