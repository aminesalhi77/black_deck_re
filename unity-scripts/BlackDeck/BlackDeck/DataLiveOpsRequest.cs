using Newtonsoft.Json;

namespace BlackDeck;

public class DataLiveOpsRequest : BaseRequest<DataLiveOpsRequest, DataLiveOpsRequestResult>
{
	public string EventId;

	public bool WasEnded;

	[JsonConstructor]
	public DataLiveOpsRequest()
	{
	}

	public DataLiveOpsRequest(string eventId, bool wasEnded)
	{
	}
}
