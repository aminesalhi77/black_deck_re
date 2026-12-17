using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkUserMetadata
{
	[JsonProperty("Statistics")]
	private NetworkUserMetadataStatistics statistics;

	[JsonIgnore]
	public NetworkUserMetadataStatistics Statistics => null;

	[JsonConstructor]
	public NetworkUserMetadata()
	{
	}

	public NetworkUserMetadata(NetworkUserMetadata other)
	{
	}

	public NetworkUserMetadata(NetworkUserMetadataStatistics statistics)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
