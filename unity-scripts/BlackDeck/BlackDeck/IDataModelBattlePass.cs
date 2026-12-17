namespace BlackDeck;

public interface IDataModelBattlePass
{
	string Id { get; }

	long AdWatchedTime { get; }

	bool IsTournamentAlert { get; }
}
