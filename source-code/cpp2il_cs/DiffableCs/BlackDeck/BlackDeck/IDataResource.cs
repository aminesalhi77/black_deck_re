namespace BlackDeck;

public interface IDataResource
{

	public int Count
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public ResourceType get_ResourceType() { }

}

