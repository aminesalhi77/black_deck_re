namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetLastReadMessage : DataHandlerBase<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
{
	protected override bool HandleRequest(DataRequestGuildChatSetLastReadMessage request, IDataRequestContext context)
	{
		return false;
	}
}
