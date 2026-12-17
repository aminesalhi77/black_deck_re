using System;

namespace BlackDeck;

[Serializable]
public enum GuildRole
{
	None = -1,
	Leader = 0,
	CoLeader = 1,
	Member = 2,
	JoinRequest = 3
}
