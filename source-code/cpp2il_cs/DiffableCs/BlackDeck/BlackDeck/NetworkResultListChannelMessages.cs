namespace BlackDeck;

public class NetworkResultListChannelMessages : NetworkBackendResult
{
	[Nullable(1)]
	public IApiChannelMessageList List; //Field offset: 0x48

	public NetworkResultListChannelMessages() { }

}

