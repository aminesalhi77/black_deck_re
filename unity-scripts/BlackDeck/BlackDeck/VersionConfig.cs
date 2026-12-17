using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class VersionConfig
{
	[JsonProperty("version_id")]
	public int versionId;

	[JsonProperty("version")]
	public string version;

	[JsonProperty("active")]
	public bool active;

	[JsonIgnore]
	private Version? _versionData;

	[JsonIgnore]
	public Version VersionData => null;
}
