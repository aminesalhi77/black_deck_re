namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentJoinRequest
{
	[JsonProperty("request_message")]
	private string requestMessage; //Field offset: 0x10
	[JsonProperty("user_info")]
	private NetworkUserInfo userInfo; //Field offset: 0x18

	[JsonIgnore]
	public string RequestMessage
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public NetworkUserInfo UserInfo
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentJoinRequest() { }

	public string get_RequestMessage() { }

	public NetworkUserInfo get_UserInfo() { }

	[OnDeserialized]
	internal void OnDeserialized(StreamingContext context) { }

}

