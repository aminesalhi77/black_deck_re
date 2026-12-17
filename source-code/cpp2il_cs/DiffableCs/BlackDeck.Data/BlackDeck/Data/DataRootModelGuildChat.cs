namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelGuildChat : DataRootModelBase, IDataModelGuildChat
{
	[JsonProperty("ReadAnnouncementRevision")]
	public ObscuredInt ReadAnnouncementRevision; //Field offset: 0x10
	[JsonProperty("CloseAnnouncementRevision")]
	public ObscuredInt CloseAnnouncementRevision; //Field offset: 0x24
	[JsonProperty("Cursor")]
	public string Cursor; //Field offset: 0x38
	[JsonProperty("LastReadMessageId")]
	public string LastReadMessageId; //Field offset: 0x40
	[JsonProperty("LastReadMessageCreateTime")]
	public ObscuredLong LastReadMessageCreateTime; //Field offset: 0x48
	[JsonProperty("SentMessagesCount")]
	public ObscuredInt SentMessagesCount; //Field offset: 0x70
	[JsonProperty("GuildLastEditTicks")]
	public ObscuredLong GuildLastEditTicks; //Field offset: 0x88

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildChat.CloseAnnouncementRevision
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildChat.Cursor
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildChat.GuildLastEditTicks
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildChat.LastReadMessageCreateTime
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildChat.LastReadMessageId
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildChat.ReadAnnouncementRevision
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildChat.SentMessagesCount
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "CloseAnnouncementRevision")]
	public int CloseAnnouncementRevisionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Cursor")]
	public string CursorProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "GuildLastEditTicks")]
	public long GuildLastEditTicksProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "LastReadMessageCreateTime")]
	public long LastReadMessageCreateTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "LastReadMessageId")]
	public string LastReadMessageIdProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "ReadAnnouncementRevision")]
	public int ReadAnnouncementRevisionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "SentMessagesCount")]
	public int SentMessagesCountProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataRootModelGuildChat() { }

	private override int BlackDeck.IDataModelGuildChat.get_CloseAnnouncementRevision() { }

	private override string BlackDeck.IDataModelGuildChat.get_Cursor() { }

	private override long BlackDeck.IDataModelGuildChat.get_GuildLastEditTicks() { }

	private override long BlackDeck.IDataModelGuildChat.get_LastReadMessageCreateTime() { }

	private override string BlackDeck.IDataModelGuildChat.get_LastReadMessageId() { }

	private override int BlackDeck.IDataModelGuildChat.get_ReadAnnouncementRevision() { }

	private override int BlackDeck.IDataModelGuildChat.get_SentMessagesCount() { }

	public int get_CloseAnnouncementRevisionProto() { }

	public string get_CursorProto() { }

	public long get_GuildLastEditTicksProto() { }

	public long get_LastReadMessageCreateTimeProto() { }

	public string get_LastReadMessageIdProto() { }

	public int get_ReadAnnouncementRevisionProto() { }

	public int get_SentMessagesCountProto() { }

	public void set_CloseAnnouncementRevisionProto(int value) { }

	public void set_CursorProto(string value) { }

	public void set_GuildLastEditTicksProto(long value) { }

	public void set_LastReadMessageCreateTimeProto(long value) { }

	public void set_LastReadMessageIdProto(string value) { }

	public void set_ReadAnnouncementRevisionProto(int value) { }

	public void set_SentMessagesCountProto(int value) { }

}

