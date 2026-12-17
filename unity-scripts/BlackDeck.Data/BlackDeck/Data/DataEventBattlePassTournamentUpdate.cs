namespace BlackDeck.Data;

public class DataEventBattlePassTournamentUpdate : IDataEventBattlePassTournamentUpdate, IDataEventBase, IEventBase
{
	public DataBattlePassTournamentUpdateRequest Request { get; }

	public DataEventBattlePassTournamentUpdate(DataBattlePassTournamentUpdateRequest request)
	{
	}
}
