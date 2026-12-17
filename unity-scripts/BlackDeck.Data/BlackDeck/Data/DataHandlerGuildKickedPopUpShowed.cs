namespace BlackDeck.Data;

internal sealed class DataHandlerGuildKickedPopUpShowed : DataHandlerBase<DataRequestGuildKickedPopUpShowed, DataResultGuildKickedPopUpShowed>
{
	protected override bool HandleRequest(DataRequestGuildKickedPopUpShowed request, IDataRequestContext context)
	{
		return false;
	}
}
