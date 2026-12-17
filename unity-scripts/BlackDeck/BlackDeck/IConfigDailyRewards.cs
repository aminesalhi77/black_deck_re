using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigDailyRewards
{
	int LineDays { get; }

	int BlockDays { get; }

	IReadOnlyList<IDataLoot> Rewards { get; }
}
