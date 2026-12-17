namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataLiveOpsRequest : BaseRequest<DataLiveOpsRequest, DataLiveOpsRequestResult>
{
	public string EventId; //Field offset: 0x48
	public bool WasEnded; //Field offset: 0x50

	[JsonConstructor]
	public DataLiveOpsRequest() { }

	public DataLiveOpsRequest(string eventId, bool wasEnded) { }

}

