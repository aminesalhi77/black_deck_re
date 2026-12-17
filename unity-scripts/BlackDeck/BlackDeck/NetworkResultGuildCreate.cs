using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildCreate : NetworkBackendResult
{
	public NetworkGuildInfo GuildInfo;

	public bool AlreadyInGuild;
}
