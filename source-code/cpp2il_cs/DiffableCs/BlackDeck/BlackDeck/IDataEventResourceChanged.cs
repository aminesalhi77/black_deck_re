namespace BlackDeck;

public interface IDataEventResourceChanged : IDataEventBase, IEventBase
{

	public int Amount
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public int get_Amount() { }

	public ResourceType get_ResourceType() { }

}

