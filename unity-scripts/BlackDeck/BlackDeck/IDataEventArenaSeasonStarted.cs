namespace BlackDeck;

public interface IDataEventArenaSeasonStarted : IDataEventBase, IEventBase
{
	DataTypes.Leagues League { get; }

	int Cups { get; }

	string LeagueSeasonChestId { get; }
}
