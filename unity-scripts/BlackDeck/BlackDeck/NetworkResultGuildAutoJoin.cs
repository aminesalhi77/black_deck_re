using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildAutoJoin : NetworkBackendResult
{
	public NetworkGuildInfo GuildInfo;

	public bool AlreadyInGuild;
}
