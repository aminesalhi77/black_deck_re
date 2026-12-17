namespace BlackDeck;

public interface IDataEventSoulsMixed : IDataEventBase, IEventBase
{

	public int Amount
	{
		 get { } //Length: 0
	}

	public ResourceType TargetSoul
	{
		 get { } //Length: 0
	}

	public int get_Amount() { }

	public ResourceType get_TargetSoul() { }

}

