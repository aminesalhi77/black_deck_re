namespace BlackDeck;

public class EventTime : IEventTime
{
	private DateTime _timeEnd; //Field offset: 0x10
	private DateTime _timeStart; //Field offset: 0x18
	private TimeSpan _timeDiff; //Field offset: 0x20

	public override TimeSpan timeDiff
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override DateTime timeEnd
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override DateTime timeStart
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EventTime() { }

	public override TimeSpan get_timeDiff() { }

	public override DateTime get_timeEnd() { }

	public override DateTime get_timeStart() { }

	public override void set_timeDiff(TimeSpan value) { }

	public override void set_timeEnd(DateTime value) { }

	public override void set_timeStart(DateTime value) { }

	public override double TimeToEndSeconds() { }

}

