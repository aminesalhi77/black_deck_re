namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateMatchmakingTicketRequest : PlayFabRequestCommon
{
	public MatchmakingPlayer Creator; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public int GiveUpAfterSeconds; //Field offset: 0x28
	public List<EntityKey> MembersToMatchWith; //Field offset: 0x30
	public string QueueName; //Field offset: 0x38

	public CreateMatchmakingTicketRequest() { }

}

