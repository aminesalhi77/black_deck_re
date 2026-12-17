namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessage
{
	[JsonProperty("protocol")]
	private int protocol; //Field offset: 0x10
	[JsonProperty("type")]
	private int type; //Field offset: 0x14
	[JsonProperty("content")]
	private string content; //Field offset: 0x18

	[JsonIgnore]
	public string Content
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Protocol
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildChatMessageType Type
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkChatMessage() { }

	public NetworkChatMessage(int protocol, int type, string content) { }

	public string get_Content() { }

	public int get_Protocol() { }

	public GuildChatMessageType get_Type() { }

}

