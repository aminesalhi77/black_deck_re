using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkChatMessageContentGuildAnnouncement
{
	[JsonProperty("message")]
	private string message;

	[JsonProperty("time")]
	private long time;

	[JsonProperty("last_not_empty_message_time")]
	private long lastNotEmptyMessageTime;

	[JsonIgnore]
	public string Message => null;

	[JsonIgnore]
	public long Time => 0L;

	[JsonIgnore]
	public long LastNotEmptyMessageTime => 0L;
}
