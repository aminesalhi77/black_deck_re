using BlackDeck.Network;

namespace BlackDeck;

public sealed class NetworkResultConsumeItem : NetworkBackendResult
{
	public string ItemInstanceId;

	public int RemainingUses;
}
