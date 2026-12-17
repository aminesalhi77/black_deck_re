using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultArenaClaimReward : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;

	public IReadOnlyList<IDataModelItem> RewardsTop100;
}
