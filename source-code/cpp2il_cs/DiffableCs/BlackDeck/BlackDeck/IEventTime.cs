namespace BlackDeck;

public interface IEventTime
{

	public TimeSpan timeDiff
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public DateTime timeEnd
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public DateTime timeStart
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TimeSpan get_timeDiff() { }

	public DateTime get_timeEnd() { }

	public DateTime get_timeStart() { }

	public void set_timeDiff(TimeSpan value) { }

	public void set_timeEnd(DateTime value) { }

	public void set_timeStart(DateTime value) { }

	public double TimeToEndSeconds() { }

}

