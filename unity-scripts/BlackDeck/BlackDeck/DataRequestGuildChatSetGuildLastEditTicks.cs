namespace BlackDeck;

public class DataRequestGuildChatSetGuildLastEditTicks : BaseRequest<DataRequestGuildChatSetGuildLastEditTicks, DataResultGuildChatSetGuildLastEditTicks>
{
	public long Ticks;

	public DataRequestGuildChatSetGuildLastEditTicks(long ticks)
	{
	}
}
