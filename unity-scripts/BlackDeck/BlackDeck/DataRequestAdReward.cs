using System;
using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestAdReward : DataBaseAdRewardClaimRequest<DataRequestAdReward, DataResultAdReward>
{
	public Place PlaceType;

	public int SlotIndex;

	public TimeSpan LeftTime;

	public string PackId;

	public TimeSpan TimeReduce;

	public bool IsSkipTicket;

	[JsonConstructor]
	public DataRequestAdReward()
	{
	}

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket)
	{
	}

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce)
	{
	}

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, int slotIndex, TimeSpan leftTime)
	{
	}

	public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, string packId)
	{
	}
}
