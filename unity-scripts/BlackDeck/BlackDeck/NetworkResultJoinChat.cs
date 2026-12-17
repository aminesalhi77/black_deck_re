using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Nakama;

namespace BlackDeck;

[Serializable]
public class NetworkResultJoinChat : NetworkBackendResult
{
	public string ChannelId;

	public IEnumerable<IUserPresence> Users;
}
