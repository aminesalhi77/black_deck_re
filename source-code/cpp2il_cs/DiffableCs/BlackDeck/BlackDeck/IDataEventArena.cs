namespace BlackDeck;

public interface IDataEventArena : IDataEventBase, IEventBase
{

	public Leagues LeagueDown
	{
		 get { } //Length: 0
	}

	public Leagues NewLeague
	{
		 get { } //Length: 0
	}

	public Leagues OldLeague
	{
		 get { } //Length: 0
	}

	public bool UpdateUI
	{
		 get { } //Length: 0
	}

	public Leagues get_LeagueDown() { }

	public Leagues get_NewLeague() { }

	public Leagues get_OldLeague() { }

	public bool get_UpdateUI() { }

}

