namespace BlackDeck.Data;

public class DataEventArenaSeasonStarted : IDataEventArenaSeasonStarted, IDataEventBase, IEventBase
{
	public DataTypes.Leagues League { get; set; }

	public int Cups { get; set; }

	public string LeagueSeasonChestId { get; set; }
}
