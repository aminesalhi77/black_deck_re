using System;

namespace BlackDeck;

public class DataRequestUpdateOffers : BaseRequest<DataRequestUpdateOffers, DataResultUpdateOffers>
{
	public bool IsDayTimerUpdate { get; }

	public bool IsDayCircleUpdate { get; }

	public DateTime TimeUtc { get; }

	public DataRequestUpdateOffers(bool isDayTimerUpdate, bool isDayCircleUpdate, DateTime timeUtc)
	{
	}
}
