namespace BlackDeck;

public interface IDungeonDurationCycle
{

	public int Cycle
	{
		 get { } //Length: 0
	}

	public int Duration
	{
		 get { } //Length: 0
	}

	public DateTime StartDate
	{
		 get { } //Length: 0
	}

	public DateTime CycleStart(DateTime now) { }

	public int get_Cycle() { }

	public int get_Duration() { }

	public DateTime get_StartDate() { }

	public ValueTuple<DateTime, DateTime> GetDataCycle(DateTime now) { }

}

