using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessage
{
	[JsonProperty("protocol")]
	private int protocol;

	[JsonProperty("type")]
	private int type;

	[JsonProperty("content")]
	private string content;

	[JsonIgnore]
	public int Protocol => 0;

	[JsonIgnore]
	public GuildChatMessageType Type => GuildChatMessageType.None;

	[JsonIgnore]
	public string Content => null;

	[JsonConstructor]
	public NetworkChatMessage()
	{
	}

	public NetworkChatMessage(int protocol, int type, string content)
	{
	}
}
