using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBan
{
	[JsonProperty("Reason")]
	private string reason;

	[JsonProperty("BanTime")]
	private long banTime;

	[JsonProperty("AutoUnbanTime")]
	private long autoUnbanTime;

	[JsonIgnore]
	public string Reason => null;

	[JsonIgnore]
	public long BanTime => 0L;

	[JsonIgnore]
	public long AutoUnbanTime => 0L;

	public override bool Equals(object obj)
	{
		return false;
	}
}
