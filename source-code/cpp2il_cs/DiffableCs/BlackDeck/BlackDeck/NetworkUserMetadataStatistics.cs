namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkUserMetadataStatistics
{
	[JsonProperty("ArenaCups")]
	private int arenaCups; //Field offset: 0x10
	[JsonProperty("DeckPower")]
	private int deckPower; //Field offset: 0x14
	[JsonProperty("Rank")]
	private int rank; //Field offset: 0x18

	[JsonIgnore]
	public int ArenaCups
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int DeckPower
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Rank
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkUserMetadataStatistics() { }

	public NetworkUserMetadataStatistics(NetworkUserMetadataStatistics other) { }

	public NetworkUserMetadataStatistics(int arenaCups, int deckPower, int rank, int maxStage) { }

	public virtual bool Equals(object obj) { }

	public int get_ArenaCups() { }

	public int get_DeckPower() { }

	public int get_Rank() { }

}

