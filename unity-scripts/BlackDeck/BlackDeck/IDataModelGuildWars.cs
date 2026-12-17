using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildWars
{
	string CurrentWarId { get; }

	IReadOnlyList<IDataModelGuildWarDailyReward> DailyReward { get; }

	IReadOnlyList<string> UsedCards { get; }

	long JoinDateTicks { get; }

	IReadOnlyList<IDataModelGuildWarSeasonReward> SeasonRewards { get; }

	bool IsNewWarAlert { get; }

	long WarEnergyRefreshTimeTicks { get; }
}
