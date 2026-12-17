namespace BlackDeck.Data;

internal sealed class DataHandlerGuildJoinedPopUpShowed : DataHandlerBase<DataRequestGuildJoinedPopUpShowed, DataResultGuildJoinedPopUpShowed>
{
	protected override bool HandleRequest(DataRequestGuildJoinedPopUpShowed request, IDataRequestContext context)
	{
		return false;
	}
}
