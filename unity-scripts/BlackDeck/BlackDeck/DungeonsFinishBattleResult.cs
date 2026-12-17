using System.Collections.Generic;

namespace BlackDeck;

public sealed class DungeonsFinishBattleResult : BaseResult
{
	public Dictionary<string, ICardLevelProgress> CardProgresses;

	public IReadOnlyList<IDataModelItem> Rewards;
}
