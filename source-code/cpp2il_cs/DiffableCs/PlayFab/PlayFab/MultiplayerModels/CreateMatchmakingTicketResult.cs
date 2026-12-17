namespace PlayFab.MultiplayerModels;

public class CreateMatchmakingTicketResult : PlayFabResultCommon
{
	[Nullable(1)]
	public string TicketId; //Field offset: 0x20

	public CreateMatchmakingTicketResult() { }

}

