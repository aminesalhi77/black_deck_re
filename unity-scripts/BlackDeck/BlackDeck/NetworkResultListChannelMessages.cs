using System;
using BlackDeck.Network;
using Nakama;

namespace BlackDeck;

[Serializable]
public class NetworkResultListChannelMessages : NetworkBackendResult
{
	public IApiChannelMessageList List;
}
