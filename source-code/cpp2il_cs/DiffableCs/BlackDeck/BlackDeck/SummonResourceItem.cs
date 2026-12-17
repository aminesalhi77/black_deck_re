namespace BlackDeck;

public class SummonResourceItem : ISummonItem
{
	public readonly ResourceType ResourceType; //Field offset: 0x10
	public readonly int Amount; //Field offset: 0x14

	public SummonResourceItem(ResourceType resourceType, int amount) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

