namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelSparringPitSlot
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public DateTime Timer
	{
		 get { } //Length: 0
	}

	public int TimeToLevelUp
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public int get_Level() { }

	public DateTime get_Timer() { }

	public int get_TimeToLevelUp() { }

}

