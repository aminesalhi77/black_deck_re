using System;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildBossAddDamage : NetworkBackendResult
{
	public long UserDamage;

	public bool IsKilled;
}
