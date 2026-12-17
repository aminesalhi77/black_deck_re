namespace BlackDeck;

public sealed class NetworkParametersOfferwallLoot : NetworkParametersBase
{
	[JsonProperty("offerwall_ids")]
	[Nullable(1)]
	public List<String> OfferwallIds; //Field offset: 0x88

	public NetworkParametersOfferwallLoot() { }

}

