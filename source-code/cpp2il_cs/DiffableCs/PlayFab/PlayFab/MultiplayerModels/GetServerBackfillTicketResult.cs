namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetServerBackfillTicketResult : PlayFabResultCommon
{
	public string CancellationReasonString; //Field offset: 0x20
	public DateTime Created; //Field offset: 0x28
	public int GiveUpAfterSeconds; //Field offset: 0x30
	public string MatchId; //Field offset: 0x38
	public List<MatchmakingPlayerWithTeamAssignment> Members; //Field offset: 0x40
	public string QueueName; //Field offset: 0x48
	public ServerDetails ServerDetails; //Field offset: 0x50
	public string Status; //Field offset: 0x58
	public string TicketId; //Field offset: 0x60

	public GetServerBackfillTicketResult() { }

}

