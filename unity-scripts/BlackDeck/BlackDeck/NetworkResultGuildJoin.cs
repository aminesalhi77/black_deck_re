using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildJoin : NetworkBackendResult
{
	public NetworkGuildInfo GuildInfo;

	public bool AlreadyInGuild;
}
