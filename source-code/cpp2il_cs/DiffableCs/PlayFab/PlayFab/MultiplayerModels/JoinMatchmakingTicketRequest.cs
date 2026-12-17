namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class JoinMatchmakingTicketRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public MatchmakingPlayer Member; //Field offset: 0x20
	public string QueueName; //Field offset: 0x28
	public string TicketId; //Field offset: 0x30

	public JoinMatchmakingTicketRequest() { }

}

