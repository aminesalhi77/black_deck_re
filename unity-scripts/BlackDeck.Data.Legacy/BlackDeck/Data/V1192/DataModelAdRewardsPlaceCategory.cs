using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

public class DataModelAdRewardsPlaceCategory
{
	[JsonProperty("c")]
	public int DayCount { get; private set; }

	[JsonProperty("c1")]
	public int ConsecutiveCount { get; private set; }

	[JsonProperty("t")]
	public long CooldownTime { get; private set; }

	[JsonConstructor]
	public DataModelAdRewardsPlaceCategory()
	{
	}
}
