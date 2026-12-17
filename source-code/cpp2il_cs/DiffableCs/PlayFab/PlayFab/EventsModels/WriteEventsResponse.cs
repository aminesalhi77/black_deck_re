namespace PlayFab.EventsModels;

public class WriteEventsResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public List<String> AssignedEventIds; //Field offset: 0x20

	public WriteEventsResponse() { }

}

