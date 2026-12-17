namespace BlackDeck;

public interface IDataEventTownHallUpgraded : IDataEventBase, IEventBase
{

	public FractionType FractionType
	{
		 get { } //Length: 0
	}

	public FractionType get_FractionType() { }

}

