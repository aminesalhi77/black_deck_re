namespace BlackDeck.Data;

internal class DataHandlerGuildChatClear : DataHandlerBase<DataRequestGuildChatClear, DataResultGuildChatClear>
{
	protected override bool HandleRequest(DataRequestGuildChatClear request, IDataRequestContext context)
	{
		return false;
	}
}
