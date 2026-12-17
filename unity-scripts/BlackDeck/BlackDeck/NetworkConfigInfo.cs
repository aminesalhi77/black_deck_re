using Newtonsoft.Json;

namespace BlackDeck;

public class NetworkConfigInfo
{
	[JsonProperty("id")]
	public string Id { get; private set; }

	[JsonProperty("config_id")]
	public string ConfigId { get; private set; }

	[JsonProperty("version_min")]
	public string VersionMin { get; private set; }

	[JsonProperty("tags")]
	public string[] Tags { get; private set; }

	[JsonProperty("url")]
	public string Url { get; private set; }

	[JsonProperty("hash")]
	public string Hash { get; private set; }

	[JsonProperty("create_time")]
	public string CreateTime { get; private set; }

	[JsonProperty("active_time")]
	public string ActiveTime { get; private set; }

	public override string ToString()
	{
		return null;
	}
}
