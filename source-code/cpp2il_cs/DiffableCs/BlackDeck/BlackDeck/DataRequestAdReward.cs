namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestAdReward : DataBaseAdRewardClaimRequest<DataRequestAdReward, DataResultAdReward>
{
	public Place PlaceType; //Field offset: 0x60
	public int SlotIndex; //Field offset: 0x64
	public TimeSpan LeftTime; //Field offset: 0x68
	public string PackId; //Field offset: 0x70
	public TimeSpan TimeReduce; //Field offset: 0x78
	public bool IsSkipTicket; //Field offset: 0x80

	[JsonConstructor]
	public DataRequestAdReward() { }

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket) { }

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce) { }

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, int slotIndex, TimeSpan leftTime) { }

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, string packId) { }

}

