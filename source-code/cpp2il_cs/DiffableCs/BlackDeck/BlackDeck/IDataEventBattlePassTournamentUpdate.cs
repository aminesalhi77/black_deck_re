namespace BlackDeck;

public interface IDataEventBattlePassTournamentUpdate : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public DataBattlePassTournamentUpdateRequest Request
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public DataBattlePassTournamentUpdateRequest get_Request() { }

}

