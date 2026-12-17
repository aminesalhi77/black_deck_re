namespace PlayFab.EventsModels;

[Nullable(0)]
[NullableContext(1)]
public class WriteEventsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public List<EventContents> Events; //Field offset: 0x20

	public WriteEventsRequest() { }

}

