namespace BlackDeck;

public class NetworkResultWriteChatMessage : NetworkBackendResult
{
	[Nullable(1)]
	public string MessageId; //Field offset: 0x48

	public NetworkResultWriteChatMessage() { }

}

