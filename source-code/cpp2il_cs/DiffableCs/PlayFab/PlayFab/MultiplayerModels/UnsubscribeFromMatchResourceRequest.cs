namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UnsubscribeFromMatchResourceRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey EntityKey; //Field offset: 0x20
	public string PubSubConnectionHandle; //Field offset: 0x28
	public string ResourceId; //Field offset: 0x30
	public uint SubscriptionVersion; //Field offset: 0x38
	public string Type; //Field offset: 0x40

	public UnsubscribeFromMatchResourceRequest() { }

}

