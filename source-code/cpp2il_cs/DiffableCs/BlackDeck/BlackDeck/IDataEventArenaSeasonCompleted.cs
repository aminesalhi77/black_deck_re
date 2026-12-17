namespace BlackDeck;

public interface IDataEventArenaSeasonCompleted : IDataEventBase, IEventBase
{

	public bool IsChest
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string LeagueSeasonChestId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int NewCups
	{
		 get { } //Length: 0
	}

	public Leagues NewLeague
	{
		 get { } //Length: 0
	}

	public int OldCups
	{
		 get { } //Length: 0
	}

	public Leagues OldLeague
	{
		 get { } //Length: 0
	}

	public int Position
	{
		 get { } //Length: 0
	}

	public bool RefreshEnemies
	{
		 get { } //Length: 0
	}

	public bool get_IsChest() { }

	[NullableContext(1)]
	public string get_LeagueSeasonChestId() { }

	public int get_NewCups() { }

	public Leagues get_NewLeague() { }

	public int get_OldCups() { }

	public Leagues get_OldLeague() { }

	public int get_Position() { }

	public bool get_RefreshEnemies() { }

}

