namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class WriteClientPlayerEventRequest : PlayFabRequestCommon
{
	public Dictionary<String, Object> Body; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public string EventName; //Field offset: 0x28
	public Nullable<DateTime> Timestamp; //Field offset: 0x30

	public WriteClientPlayerEventRequest() { }

}

