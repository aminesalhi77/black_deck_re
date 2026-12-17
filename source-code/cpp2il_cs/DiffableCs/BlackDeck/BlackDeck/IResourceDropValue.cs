namespace BlackDeck;

public interface IResourceDropValue
{

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public int Value
	{
		 get { } //Length: 0
	}

	public ResourceType get_ResourceType() { }

	public int get_Value() { }

}

