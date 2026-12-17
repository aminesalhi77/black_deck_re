using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersCheatGuildWarChangeStartTime : NetworkParametersBase
{
	[JsonProperty("war_id")]
	public string warId;

	[JsonProperty("date_start")]
	public long dateStart;
}
