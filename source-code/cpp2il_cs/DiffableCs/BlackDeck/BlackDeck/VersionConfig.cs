namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class VersionConfig
{
	[JsonProperty("version_id")]
	public int versionId; //Field offset: 0x10
	[JsonProperty("version")]
	public string version; //Field offset: 0x18
	[JsonProperty("active")]
	public bool active; //Field offset: 0x20
	[JsonIgnore]
	[Nullable(2)]
	private Version _versionData; //Field offset: 0x28

	[JsonIgnore]
	public Version VersionData
	{
		 get { } //Length: 232
	}

	public VersionConfig() { }

	public Version get_VersionData() { }

}

