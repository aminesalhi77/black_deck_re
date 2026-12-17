namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildChatSetLastReadMessage : BaseRequest<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
{
	public string MessageId; //Field offset: 0x48
	public long CreateTime; //Field offset: 0x50

	public DataRequestGuildChatSetLastReadMessage(string messageId, long createTime) { }

}

