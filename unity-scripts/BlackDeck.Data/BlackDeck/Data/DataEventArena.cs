namespace BlackDeck.Data;

public sealed class DataEventArena : IDataEventArena, IDataEventBase, IEventBase
{
	public DataTypes.Leagues OldLeague { get; set; }

	public DataTypes.Leagues NewLeague { get; set; }

	public DataTypes.Leagues LeagueDown { get; set; }

	public bool UpdateUI { get; set; }
}
