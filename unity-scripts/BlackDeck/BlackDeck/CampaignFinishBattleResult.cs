using System.Collections.Generic;

namespace BlackDeck;

public sealed class CampaignFinishBattleResult : BaseResult
{
	public Dictionary<string, ICardLevelProgress> CardProgresses;

	public IReadOnlyList<IDataModelItem> Rewards;
}
