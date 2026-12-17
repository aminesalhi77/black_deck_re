namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerGuildChatSetLastReadMessage : DataHandlerBase<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
{

	public DataHandlerGuildChatSetLastReadMessage() { }

	protected virtual bool HandleRequest(DataRequestGuildChatSetLastReadMessage request, IDataRequestContext context) { }

}

