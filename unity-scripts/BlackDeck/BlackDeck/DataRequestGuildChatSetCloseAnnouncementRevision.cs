namespace BlackDeck;

public class DataRequestGuildChatSetCloseAnnouncementRevision : BaseRequest<DataRequestGuildChatSetCloseAnnouncementRevision, DataResultGuildChatSetCloseAnnouncementRevision>
{
	public int Revision;

	public DataRequestGuildChatSetCloseAnnouncementRevision(int revision)
	{
	}
}
