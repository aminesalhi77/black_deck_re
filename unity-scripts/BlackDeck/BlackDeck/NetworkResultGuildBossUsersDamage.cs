using System;
using System.Collections.Generic;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public class NetworkResultGuildBossUsersDamage : NetworkBackendResult
{
	public List<UserDamageInfo> Users;
}
