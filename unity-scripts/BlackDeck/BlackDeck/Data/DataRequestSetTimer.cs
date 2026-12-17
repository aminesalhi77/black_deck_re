using System;

namespace BlackDeck.Data;

public class DataRequestSetTimer : BaseRequest<DataRequestSetTimer, DataResultSetTimer>
{
	public TimersType TimersType { get; }

	public DateTime Value { get; }

	public DataRequestSetTimer(TimersType timersType, DateTime value)
	{
	}
}
