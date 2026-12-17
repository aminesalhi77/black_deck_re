using Newtonsoft.Json;

namespace SayKitInternal;

public class SayGamesServicesTag
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; }

	[JsonProperty("target")]
	public string Target { get; set; }

	[JsonProperty("commit")]
	public SGSGitLabCommit Commit { get; set; }

	[JsonProperty("release")]
	public object Release { get; set; }

	[JsonProperty("protected")]
	public bool Protected { get; set; }

	[JsonProperty("created_at")]
	public string CreatedAt { get; set; }

	public SayGamesServicesTag(string name)
	{
	}
}
