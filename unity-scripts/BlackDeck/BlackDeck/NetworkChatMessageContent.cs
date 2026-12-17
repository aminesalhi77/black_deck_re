using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContent
{
	[JsonProperty("message")]
	private string message;

	[JsonProperty("user_info")]
	private NetworkUserInfo userInfo;

	[JsonIgnore]
	public string Message => null;

	[JsonIgnore]
	public NetworkUserInfo UserInfo => null;

	public NetworkChatMessageContent(string message, NetworkUserInfo userInfo)
	{
	}
}
