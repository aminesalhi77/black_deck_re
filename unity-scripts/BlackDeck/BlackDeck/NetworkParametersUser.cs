using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkParametersUser : NetworkParametersBase
{
	[JsonProperty("UserId")]
	public new string UserId;
}
