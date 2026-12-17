using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class ProfileCheckGuildData
{
	[JsonProperty("JoinRequestCount")]
	private int joinRequestCount;

	[JsonProperty("BansCount")]
	private int bansCount;

	[JsonIgnore]
	public int JoinRequestCount => 0;

	[JsonIgnore]
	public int BansCount => 0;

	[JsonConstructor]
	public ProfileCheckGuildData()
	{
	}
}
