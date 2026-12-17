namespace BlackDeck;

public interface IDataModelGuildChat
{
	int ReadAnnouncementRevision { get; }

	int CloseAnnouncementRevision { get; }

	string Cursor { get; }

	string LastReadMessageId { get; }

	long LastReadMessageCreateTime { get; }

	int SentMessagesCount { get; }

	long GuildLastEditTicks { get; }
}
