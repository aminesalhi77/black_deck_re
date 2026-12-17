using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentJoinRequest
{
	[JsonProperty("request_message")]
	private string requestMessage;

	[JsonProperty("user_info")]
	private NetworkUserInfo userInfo;

	[JsonIgnore]
	public string RequestMessage => null;

	[JsonIgnore]
	public NetworkUserInfo UserInfo => null;

	[OnDeserialized]
	internal void OnDeserialized(StreamingContext context)
	{
	}
}
