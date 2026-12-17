namespace BlackDeck;

public class DataRequestGuildChatSetSentMessagesCount : BaseRequest<DataRequestGuildChatSetSentMessagesCount, DataResultGuildChatSetSentMessagesCount>
{
	public int Count;

	public DataRequestGuildChatSetSentMessagesCount(int count)
	{
	}
}
