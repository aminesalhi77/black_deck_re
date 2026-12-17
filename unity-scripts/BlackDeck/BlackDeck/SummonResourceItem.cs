namespace BlackDeck;

public class SummonResourceItem : ISummonItem
{
	public readonly ConfigEnums.ResourceType ResourceType;

	public readonly int Amount;

	public SummonResourceItem(ConfigEnums.ResourceType resourceType, int amount)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
