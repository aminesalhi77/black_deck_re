namespace BlackDeck;

public class DataRequestGuildChatSetCursor : BaseRequest<DataRequestGuildChatSetCursor, DataResultGuildChatSetCursor>
{
	public string Cursor;

	public DataRequestGuildChatSetCursor(string cursor)
	{
	}
}
