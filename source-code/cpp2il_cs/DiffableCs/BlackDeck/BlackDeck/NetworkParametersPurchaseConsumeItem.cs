namespace BlackDeck;

public class NetworkParametersPurchaseConsumeItem : NetworkParametersBase
{
	[JsonProperty("ItemId")]
	[Nullable(1)]
	public string itemId; //Field offset: 0x88

	public NetworkParametersPurchaseConsumeItem() { }

}

