using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildLevel
{
	[JsonProperty("CurrentExp")]
	private int currentExp;

	[JsonProperty("MaxExp")]
	private int maxExp;

	[JsonIgnore]
	public int CurrentTotalExp => 0;

	[JsonIgnore]
	public int MaxExp => 0;

	public override bool Equals(object obj)
	{
		return false;
	}
}
