namespace PlayFab.ClientModels;

public class WriteEventResponse : PlayFabResultCommon
{
	[Nullable(1)]
	public string EventId; //Field offset: 0x20

	public WriteEventResponse() { }

}

