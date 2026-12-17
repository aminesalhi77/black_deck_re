namespace BlackDeck;

public sealed class NetworkResultConsumeItem : NetworkBackendResult
{
	[Nullable(1)]
	public string ItemInstanceId; //Field offset: 0x48
	public int RemainingUses; //Field offset: 0x50

	public NetworkResultConsumeItem() { }

}

