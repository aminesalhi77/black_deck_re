using System.Collections.Generic;

namespace BlackDeck;

public sealed class CampaignStartBattleResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Reward;
}
