using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultGuildWarClaimDailyRewards : BaseResult
{
	public IReadOnlyList<IGuildWarDayliReward> Rewards;
}
