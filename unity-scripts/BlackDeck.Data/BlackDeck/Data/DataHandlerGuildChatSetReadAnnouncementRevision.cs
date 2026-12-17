namespace BlackDeck.Data;

internal class DataHandlerGuildChatSetReadAnnouncementRevision : DataHandlerBase<DataRequestGuildChatSetReadAnnouncementRevision, DataResultGuildChatSetReadAnnouncementRevision>
{
	protected override bool HandleRequest(DataRequestGuildChatSetReadAnnouncementRevision request, IDataRequestContext context)
	{
		return false;
	}
}
