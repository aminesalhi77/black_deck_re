namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContent
{
	[JsonProperty("message")]
	private string message; //Field offset: 0x10
	[JsonProperty("user_info")]
	private NetworkUserInfo userInfo; //Field offset: 0x18

	[JsonIgnore]
	public string Message
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkUserInfo UserInfo
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContent(string message, NetworkUserInfo userInfo) { }

	public string get_Message() { }

	public NetworkUserInfo get_UserInfo() { }

}

