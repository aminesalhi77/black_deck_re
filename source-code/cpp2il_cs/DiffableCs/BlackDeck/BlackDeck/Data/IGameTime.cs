namespace BlackDeck.Data;

[NullableContext(1)]
public interface IGameTime
{

	public DateTime Now
	{
		 get { } //Length: 0
	}

	public DateTime Add(TimeSpan fromDays) { }

	public DateTime get_Now() { }

	public DateTime GetServerTime(TimeSpan withShift) { }

	public DateTime GetServerTime(IDataPlayer player) { }

	public DateTime GetUtcTime(IDataPlayer player) { }

}

