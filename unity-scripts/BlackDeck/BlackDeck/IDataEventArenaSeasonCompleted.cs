namespace BlackDeck;

public interface IDataEventArenaSeasonCompleted : IDataEventBase, IEventBase
{
	DataTypes.Leagues OldLeague { get; }

	DataTypes.Leagues NewLeague { get; }

	int OldCups { get; }

	int NewCups { get; }

	bool IsChest { get; }

	bool RefreshEnemies { get; }

	string LeagueSeasonChestId { get; }

	int Position { get; }
}
