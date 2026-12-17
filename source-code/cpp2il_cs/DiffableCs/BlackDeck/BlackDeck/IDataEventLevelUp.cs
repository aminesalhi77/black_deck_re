namespace BlackDeck;

public interface IDataEventLevelUp : IDataEventBase, IEventBase
{

	public int LevelFrom
	{
		 get { } //Length: 0
	}

	public int LevelTo
	{
		 get { } //Length: 0
	}

	public int get_LevelFrom() { }

	public int get_LevelTo() { }

}

