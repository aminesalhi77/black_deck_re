namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildAnnouncementMessage
{
	[JsonProperty("Message")]
	private string message; //Field offset: 0x10
	[JsonProperty("Time")]
	private long time; //Field offset: 0x18
	[JsonProperty("Revision")]
	private int revision; //Field offset: 0x20
	[JsonProperty("LastNotEmptyMessageTime")]
	private long lastNotEmptyMessageTime; //Field offset: 0x28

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
	public int Revision
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public long Time
	{
		 get { } //Length: 8
	}

	public NetworkGuildAnnouncementMessage() { }

	public virtual bool Equals(object obj) { }

	public long get_LastNotEmptyMessageTime() { }

	public string get_Message() { }

	public int get_Revision() { }

	public long get_Time() { }

}

