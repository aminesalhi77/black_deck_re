namespace BlackDeck;

public interface IDataEventBattlePassTournamentUpdate : IDataEventBase, IEventBase
{
	DataBattlePassTournamentUpdateRequest Request { get; }
}
