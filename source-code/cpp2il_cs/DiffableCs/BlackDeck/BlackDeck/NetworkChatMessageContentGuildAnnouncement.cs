namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildAnnouncement
{
	[JsonProperty("message")]
	private string message; //Field offset: 0x10
	[JsonProperty("time")]
	private long time; //Field offset: 0x18
	[JsonProperty("last_not_empty_message_time")]
	private long lastNotEmptyMessageTime; //Field offset: 0x20

	[JsonIgnore]
	public long LastNotEmptyMessageTime
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Message
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public long Time
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildAnnouncement() { }

	public long get_LastNotEmptyMessageTime() { }

	public string get_Message() { }

	public long get_Time() { }

}

