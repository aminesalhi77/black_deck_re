using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildAnnouncementMessage
{
	[JsonProperty("Message")]
	private string message;

	[JsonProperty("Time")]
	private long time;

	[JsonProperty("Revision")]
	private int revision;

	[JsonProperty("LastNotEmptyMessageTime")]
	private long lastNotEmptyMessageTime;

	[JsonIgnore]
	public string Message => null;

	[JsonIgnore]
	public long Time => 0L;

	[JsonIgnore]
	public int Revision => 0;

	[JsonIgnore]
	public long LastNotEmptyMessageTime => 0L;

	public override bool Equals(object obj)
	{
		return false;
	}
}
