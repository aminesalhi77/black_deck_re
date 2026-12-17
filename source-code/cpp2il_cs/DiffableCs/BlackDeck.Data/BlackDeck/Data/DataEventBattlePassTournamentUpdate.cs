namespace BlackDeck.Data;

public class DataEventBattlePassTournamentUpdate : IDataEventBattlePassTournamentUpdate, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly DataBattlePassTournamentUpdateRequest <Request>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override DataBattlePassTournamentUpdateRequest Request
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventBattlePassTournamentUpdate(DataBattlePassTournamentUpdateRequest request) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override DataBattlePassTournamentUpdateRequest get_Request() { }

}

