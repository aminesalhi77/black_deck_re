namespace BlackDeck;

public interface IDataModelAdRewardsPlaceCategory
{
	int DayCount { get; }

	int ConsecutiveCount { get; }

	int TotalCount { get; }

	long CooldownTime { get; }
}
