namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetCloseAnnouncementRevision : DataHandlerBase<DataRequestGuildChatSetCloseAnnouncementRevision, DataResultGuildChatSetCloseAnnouncementRevision>
{
	protected override bool HandleRequest(DataRequestGuildChatSetCloseAnnouncementRevision request, IDataRequestContext context)
	{
		return false;
	}
}
