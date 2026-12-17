namespace PlayFab.MultiplayerModels;

public class ListMatchmakingTicketsForPlayerResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<String> TicketIds; //Field offset: 0x20

	public ListMatchmakingTicketsForPlayerResult() { }

}

