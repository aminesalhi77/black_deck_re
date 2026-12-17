using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildBossFinishBattle : BaseResult
{
	public Dictionary<string, ICardLevelProgress> CardProgresses;
}
