namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetMatchmakingTicketResult : PlayFabResultCommon
{
	public string CancellationReasonString; //Field offset: 0x20
	public Nullable<UInt32> ChangeNumber; //Field offset: 0x28
	public DateTime Created; //Field offset: 0x30
	public EntityKey Creator; //Field offset: 0x38
	public int GiveUpAfterSeconds; //Field offset: 0x40
	public string MatchId; //Field offset: 0x48
	public List<MatchmakingPlayer> Members; //Field offset: 0x50
	public List<EntityKey> MembersToMatchWith; //Field offset: 0x58
	public string QueueName; //Field offset: 0x60
	public string Status; //Field offset: 0x68
	public string TicketId; //Field offset: 0x70

	public GetMatchmakingTicketResult() { }

}

