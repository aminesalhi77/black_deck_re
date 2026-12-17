using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelRewardDaily
{
	int Day { get; }

	IReadOnlyList<IDataModelItem> Rewards { get; }
}
