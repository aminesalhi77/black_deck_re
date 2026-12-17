namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateServerMatchmakingTicketRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public int GiveUpAfterSeconds; //Field offset: 0x20
	public List<MatchmakingPlayer> Members; //Field offset: 0x28
	public string QueueName; //Field offset: 0x30

	public CreateServerMatchmakingTicketRequest() { }

}

