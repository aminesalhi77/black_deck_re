namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetSentMessagesCount : DataHandlerBase<DataRequestGuildChatSetSentMessagesCount, DataResultGuildChatSetSentMessagesCount>
{
	protected override bool HandleRequest(DataRequestGuildChatSetSentMessagesCount request, IDataRequestContext context)
	{
		return false;
	}
}
