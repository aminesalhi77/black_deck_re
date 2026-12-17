namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestLiveOpsEnd : BaseRequest<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
{
	public string EventId; //Field offset: 0x48
	public int Position; //Field offset: 0x50
	public int Points; //Field offset: 0x54
	public bool IsDefaultPurchased; //Field offset: 0x58
	public bool IsPremiumPurchased; //Field offset: 0x59

	[JsonConstructor]
	public DataRequestLiveOpsEnd() { }

	public DataRequestLiveOpsEnd(string eventId, int position, int points, bool isDefaultPurchased, bool isPremiumPurchased) { }

}

