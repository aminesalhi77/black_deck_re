namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CancelAllServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string QueueName; //Field offset: 0x28

	public CancelAllServerBackfillTicketsForPlayerRequest() { }

}

