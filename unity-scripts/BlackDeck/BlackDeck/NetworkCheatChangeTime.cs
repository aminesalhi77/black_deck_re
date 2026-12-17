using Newtonsoft.Json;

namespace BlackDeck;

public class NetworkCheatChangeTime : NetworkParametersBase
{
	[JsonProperty("offset")]
	public long offset;
}
