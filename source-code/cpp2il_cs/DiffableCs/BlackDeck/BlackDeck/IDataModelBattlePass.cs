namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelBattlePass
{

	public long AdWatchedTime
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsTournamentAlert
	{
		 get { } //Length: 0
	}

	public long get_AdWatchedTime() { }

	public string get_Id() { }

	public bool get_IsTournamentAlert() { }

}

