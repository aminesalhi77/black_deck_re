namespace BlackDeck;

public sealed class NetworkResultOfferwallGet : NetworkBackendResult
{
	[JsonProperty("offer_walls")]
	[Nullable(1)]
	public List<Offerwall> Offerwalls; //Field offset: 0x48

	public NetworkResultOfferwallGet() { }

}

