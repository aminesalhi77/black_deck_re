using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultArenaMissionsRewardsClaim : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;
}
