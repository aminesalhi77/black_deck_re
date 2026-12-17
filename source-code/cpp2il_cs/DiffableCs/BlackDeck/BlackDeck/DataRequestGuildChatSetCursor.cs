namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildChatSetCursor : BaseRequest<DataRequestGuildChatSetCursor, DataResultGuildChatSetCursor>
{
	public string Cursor; //Field offset: 0x48

	public DataRequestGuildChatSetCursor(string cursor) { }

}

