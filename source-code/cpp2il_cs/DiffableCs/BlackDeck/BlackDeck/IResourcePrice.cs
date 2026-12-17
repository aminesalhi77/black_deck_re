namespace BlackDeck;

[NullableContext(1)]
public interface IResourcePrice
{

	public int ResourceAmount
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public IResourcePrice ConvertType(ResourceType newType, float amountMultiplier = 1) { }

	public int get_ResourceAmount() { }

	public ResourceType get_ResourceType() { }

}

