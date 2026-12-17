namespace BlackDeck;

public interface IDataEventArenaSeasonStarted : IDataEventBase, IEventBase
{

	public int Cups
	{
		 get { } //Length: 0
	}

	public Leagues League
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string LeagueSeasonChestId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_Cups() { }

	public Leagues get_League() { }

	[NullableContext(1)]
	public string get_LeagueSeasonChestId() { }

}

