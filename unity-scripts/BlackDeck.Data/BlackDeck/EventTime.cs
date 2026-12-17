using System;

namespace BlackDeck;

[Serializable]
public class EventTime : IEventTime
{
	private DateTime _timeEnd;

	private DateTime _timeStart;

	private TimeSpan _timeDiff;

	public DateTime timeEnd
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime timeStart
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public TimeSpan timeDiff
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public double TimeToEndSeconds()
	{
		return 0.0;
	}
}
