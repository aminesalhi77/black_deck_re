using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersFragmentsSendHelp : NetworkParametersBase
{
	[JsonProperty("TargetUser")]
	public string TargetUser;

	[JsonProperty("MessageId")]
	public string MessageId;

	[JsonProperty("Count")]
	public int Count;

	[JsonProperty("AddExp")]
	public int AddExp;

	[JsonProperty("MaxExp")]
	public int MaxExp;
}
