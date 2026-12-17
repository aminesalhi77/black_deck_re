using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelGuildChat : DataRootModelBase, IDataModelGuildChat
{
	[JsonProperty("ReadAnnouncementRevision")]
	public ObscuredInt ReadAnnouncementRevision;

	[JsonProperty("CloseAnnouncementRevision")]
	public ObscuredInt CloseAnnouncementRevision;

	[JsonProperty("Cursor")]
	public string Cursor;

	[JsonProperty("LastReadMessageId")]
	public string LastReadMessageId;

	[JsonProperty("LastReadMessageCreateTime")]
	public ObscuredLong LastReadMessageCreateTime;

	[JsonProperty("SentMessagesCount")]
	public ObscuredInt SentMessagesCount;

	[JsonProperty("GuildLastEditTicks")]
	public ObscuredLong GuildLastEditTicks;

	[ProtoMember(1, Name = "ReadAnnouncementRevision")]
	[JsonIgnore]
	public int ReadAnnouncementRevisionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "CloseAnnouncementRevision")]
	public int CloseAnnouncementRevisionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Cursor")]
	[JsonIgnore]
	public string CursorProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "LastReadMessageId")]
	public string LastReadMessageIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "LastReadMessageCreateTime")]
	public long LastReadMessageCreateTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "SentMessagesCount")]
	[JsonIgnore]
	public int SentMessagesCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "GuildLastEditTicks")]
	public long GuildLastEditTicksProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	int IDataModelGuildChat.ReadAnnouncementRevision => 0;

	[JsonIgnore]
	int IDataModelGuildChat.CloseAnnouncementRevision => 0;

	[JsonIgnore]
	string IDataModelGuildChat.Cursor => null;

	[JsonIgnore]
	string IDataModelGuildChat.LastReadMessageId => null;

	[JsonIgnore]
	long IDataModelGuildChat.LastReadMessageCreateTime => 0L;

	[JsonIgnore]
	int IDataModelGuildChat.SentMessagesCount => 0;

	[JsonIgnore]
	long IDataModelGuildChat.GuildLastEditTicks => 0L;
}
