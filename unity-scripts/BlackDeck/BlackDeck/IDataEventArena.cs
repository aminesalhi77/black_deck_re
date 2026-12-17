namespace BlackDeck;

public interface IDataEventArena : IDataEventBase, IEventBase
{
	DataTypes.Leagues OldLeague { get; }

	DataTypes.Leagues NewLeague { get; }

	DataTypes.Leagues LeagueDown { get; }

	bool UpdateUI { get; }
}
