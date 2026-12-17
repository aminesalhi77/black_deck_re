namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetCursor : DataHandlerBase<DataRequestGuildChatSetCursor, DataResultGuildChatSetCursor>
{
	protected override bool HandleRequest(DataRequestGuildChatSetCursor request, IDataRequestContext context)
	{
		return false;
	}
}
