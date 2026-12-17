namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildChat
{

	public int CloseAnnouncementRevision
	{
		 get { } //Length: 0
	}

	public string Cursor
	{
		 get { } //Length: 0
	}

	public long GuildLastEditTicks
	{
		 get { } //Length: 0
	}

	public long LastReadMessageCreateTime
	{
		 get { } //Length: 0
	}

	public string LastReadMessageId
	{
		 get { } //Length: 0
	}

	public int ReadAnnouncementRevision
	{
		 get { } //Length: 0
	}

	public int SentMessagesCount
	{
		 get { } //Length: 0
	}

	public int get_CloseAnnouncementRevision() { }

	public string get_Cursor() { }

	public long get_GuildLastEditTicks() { }

	public long get_LastReadMessageCreateTime() { }

	public string get_LastReadMessageId() { }

	public int get_ReadAnnouncementRevision() { }

	public int get_SentMessagesCount() { }

}

