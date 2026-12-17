namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetGuildLastEditTicks : DataHandlerBase<DataRequestGuildChatSetGuildLastEditTicks, DataResultGuildChatSetGuildLastEditTicks>
{
	protected override bool HandleRequest(DataRequestGuildChatSetGuildLastEditTicks request, IDataRequestContext context)
	{
		return false;
	}
}
