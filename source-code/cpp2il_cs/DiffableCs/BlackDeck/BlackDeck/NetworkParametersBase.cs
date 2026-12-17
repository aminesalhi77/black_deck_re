namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersBase
{
	public string Key; //Field offset: 0x10
	public string Version; //Field offset: 0x18
	public int BuildCode; //Field offset: 0x20
	public string SessionId; //Field offset: 0x28
	public long TimeClient; //Field offset: 0x30
	public string Platform; //Field offset: 0x38
	[JsonProperty("request_id")]
	public string RequestId; //Field offset: 0x40
	[JsonProperty("tech_group")]
	public int TechGroup; //Field offset: 0x48
	[JsonProperty("build_branch")]
	public string BuildBranch; //Field offset: 0x50
	[JsonProperty("idfa")]
	public string Idfa; //Field offset: 0x58
	[JsonProperty("user_id")]
	public string UserId; //Field offset: 0x60
	[JsonProperty("possible_user_id")]
	public string PossibleUserId; //Field offset: 0x68
	[JsonProperty("device_id")]
	public string DeviceId; //Field offset: 0x70
	[JsonProperty("device_id_alt")]
	public string DeviceIdAletrnative; //Field offset: 0x78
	[JsonProperty("ab_group")]
	public Nullable<Int32> AbGroup; //Field offset: 0x80

	public NetworkParametersBase() { }

}

