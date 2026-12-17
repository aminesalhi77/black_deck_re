namespace BlackDeck;

public sealed class NetworkResultAccountInfo : NetworkBackendResult
{
	[JsonProperty("AccountInfo")]
	[Nullable(1)]
	public NetworkPlayer AccountInfo; //Field offset: 0x48

	public NetworkResultAccountInfo() { }

}

