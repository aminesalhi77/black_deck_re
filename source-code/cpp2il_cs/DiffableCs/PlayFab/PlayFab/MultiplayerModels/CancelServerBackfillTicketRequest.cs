namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CancelServerBackfillTicketRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public string QueueName; //Field offset: 0x20
	public string TicketId; //Field offset: 0x28

	public CancelServerBackfillTicketRequest() { }

}

