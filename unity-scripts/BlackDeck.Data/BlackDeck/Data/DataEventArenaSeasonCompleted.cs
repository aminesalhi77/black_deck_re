namespace BlackDeck.Data;

public class DataEventArenaSeasonCompleted : IDataEventArenaSeasonCompleted, IDataEventBase, IEventBase
{
	public DataTypes.Leagues OldLeague { get; set; }

	public DataTypes.Leagues NewLeague { get; set; }

	public int OldCups { get; set; }

	public int NewCups { get; set; }

	public bool IsChest { get; set; }

	public bool RefreshEnemies { get; set; }

	public string LeagueSeasonChestId { get; set; }

	public int Position { get; set; }
}
