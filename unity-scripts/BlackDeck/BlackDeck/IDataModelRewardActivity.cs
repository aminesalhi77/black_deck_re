using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelRewardActivity
{
	IReadOnlyList<IDataModelItem> Rewards { get; }

	bool IsClaim { get; }
}
