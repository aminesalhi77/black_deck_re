using System;

namespace BlackDeck.Data;

public class DataRequestUpdateCircleTimer : BaseRequest<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
{
	public TimersType TimersType { get; }

	public DateTime ServerTime { get; }

	public DataRequestUpdateCircleTimer(TimersType timersType, DateTime serverTime)
	{
	}
}
