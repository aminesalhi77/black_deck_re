namespace BlackDeck;

public interface IDataEventTownHallCardClassUpgraded : IDataEventBase, IEventBase
{

	public int ClassLevel
	{
		 get { } //Length: 0
	}

	public CardClassType ClassType
	{
		 get { } //Length: 0
	}

	public int get_ClassLevel() { }

	public CardClassType get_ClassType() { }

}

