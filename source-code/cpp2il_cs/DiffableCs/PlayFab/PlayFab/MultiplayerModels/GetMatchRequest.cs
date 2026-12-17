namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetMatchRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public bool EscapeObject; //Field offset: 0x20
	public string MatchId; //Field offset: 0x28
	public string QueueName; //Field offset: 0x30
	public bool ReturnMemberAttributes; //Field offset: 0x38

	public GetMatchRequest() { }

}

