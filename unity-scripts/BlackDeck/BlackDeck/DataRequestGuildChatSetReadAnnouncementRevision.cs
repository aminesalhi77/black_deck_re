namespace BlackDeck;

public class DataRequestGuildChatSetReadAnnouncementRevision : BaseRequest<DataRequestGuildChatSetReadAnnouncementRevision, DataResultGuildChatSetReadAnnouncementRevision>
{
	public int Revision;

	public DataRequestGuildChatSetReadAnnouncementRevision(int revision)
	{
	}
}
