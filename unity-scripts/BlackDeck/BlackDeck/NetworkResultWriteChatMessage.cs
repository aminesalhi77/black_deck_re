using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultWriteChatMessage : NetworkBackendResult
{
	public string MessageId;
}
