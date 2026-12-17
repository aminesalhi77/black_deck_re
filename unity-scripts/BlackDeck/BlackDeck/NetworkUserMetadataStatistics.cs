using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkUserMetadataStatistics
{
	[JsonProperty("ArenaCups")]
	private int arenaCups;

	[JsonProperty("DeckPower")]
	private int deckPower;

	[JsonProperty("Rank")]
	private int rank;

	[JsonIgnore]
	public int ArenaCups => 0;

	[JsonIgnore]
	public int DeckPower => 0;

	[JsonIgnore]
	public int Rank => 0;

	[JsonConstructor]
	public NetworkUserMetadataStatistics()
	{
	}

	public NetworkUserMetadataStatistics(NetworkUserMetadataStatistics other)
	{
	}

	public NetworkUserMetadataStatistics(int arenaCups, int deckPower, int rank, int maxStage)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
