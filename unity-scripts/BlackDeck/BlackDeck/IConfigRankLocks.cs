using System;

namespace BlackDeck;

public interface IConfigRankLocks
{
	IRankLock[] Locks { get; }

	DateTime NewbieUnlockDate { get; }

	bool IsDeepLinkingEnabled { get; }

	IRankLock Get(ConfigEnums.LockFeature feature);
}
