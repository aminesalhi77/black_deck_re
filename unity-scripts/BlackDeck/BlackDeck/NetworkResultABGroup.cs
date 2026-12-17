using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultABGroup
{
	[JsonIgnore]
	private Version? _versionData;

	[JsonIgnore]
	public Version VersionData => null;

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	[JsonProperty("device_id")]
	public string? DeviceId { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

	[JsonProperty("ab_group")]
	public int ABGroup { get; set; }

	[JsonProperty("created_at")]
	public long CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public long UpdatedAt { get; set; }
}
