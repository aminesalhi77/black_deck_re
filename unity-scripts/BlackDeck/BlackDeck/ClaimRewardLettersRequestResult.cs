using System.Collections.Generic;

namespace BlackDeck;

public sealed class ClaimRewardLettersRequestResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
