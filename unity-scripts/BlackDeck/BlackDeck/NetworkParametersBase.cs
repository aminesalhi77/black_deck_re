using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersBase
{
	public string Key;

	public string Version;

	public int BuildCode;

	public string SessionId;

	public long TimeClient;

	public string Platform;

	[JsonProperty("request_id")]
	public string RequestId;

	[JsonProperty("tech_group")]
	public int TechGroup;

	[JsonProperty("build_branch")]
	public string BuildBranch;

	[JsonProperty("idfa")]
	public string Idfa;

	[JsonProperty("user_id")]
	public string UserId;

	[JsonProperty("possible_user_id")]
	public string PossibleUserId;

	[JsonProperty("device_id")]
	public string DeviceId;

	[JsonProperty("device_id_alt")]
	public string DeviceIdAletrnative;

	[JsonProperty("ab_group")]
	public int? AbGroup;
}
