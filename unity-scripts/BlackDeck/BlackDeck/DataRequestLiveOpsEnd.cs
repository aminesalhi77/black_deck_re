using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestLiveOpsEnd : BaseRequest<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
{
	public string EventId;

	public int Position;

	public int Points;

	public bool IsDefaultPurchased;

	public bool IsPremiumPurchased;

	[JsonConstructor]
	public DataRequestLiveOpsEnd()
	{
	}

	public DataRequestLiveOpsEnd(string eventId, int position, int points, bool isDefaultPurchased, bool isPremiumPurchased)
	{
	}
}
