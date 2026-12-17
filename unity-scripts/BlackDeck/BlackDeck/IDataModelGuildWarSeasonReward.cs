namespace BlackDeck;

public interface IDataModelGuildWarSeasonReward
{
	int Week { get; }

	int Year { get; }

	bool IsClaimed { get; }
}
