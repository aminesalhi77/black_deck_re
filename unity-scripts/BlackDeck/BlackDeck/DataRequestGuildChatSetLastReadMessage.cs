namespace BlackDeck;

public class DataRequestGuildChatSetLastReadMessage : BaseRequest<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
{
	public string MessageId;

	public long CreateTime;

	public DataRequestGuildChatSetLastReadMessage(string messageId, long createTime)
	{
	}
}
