namespace BlackDeck;

public interface ISoulCraftPrice
{

	public int Price
	{
		 get { } //Length: 0
	}

	public ResourceType TargetResourceType
	{
		 get { } //Length: 0
	}

	public int get_Price() { }

	public ResourceType get_TargetResourceType() { }

}

