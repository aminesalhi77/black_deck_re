using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildMetadataBosses
{
	[JsonProperty("TimeShift")]
	private int timeShift;

	[JsonIgnore]
	public int TimeShift => 0;

	public override bool Equals(object obj)
	{
		return false;
	}
}
