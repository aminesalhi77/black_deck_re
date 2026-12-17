namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkUserMetadata
{
	[JsonProperty("Statistics")]
	private NetworkUserMetadataStatistics statistics; //Field offset: 0x10

	[JsonIgnore]
	public NetworkUserMetadataStatistics Statistics
	{
		 get { } //Length: 8
	}

	[JsonConstructor]
	public NetworkUserMetadata() { }

	public NetworkUserMetadata(NetworkUserMetadata other) { }

	public NetworkUserMetadata(NetworkUserMetadataStatistics statistics) { }

	public virtual bool Equals(object obj) { }

	public NetworkUserMetadataStatistics get_Statistics() { }

}

