using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class MissionClaimResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
