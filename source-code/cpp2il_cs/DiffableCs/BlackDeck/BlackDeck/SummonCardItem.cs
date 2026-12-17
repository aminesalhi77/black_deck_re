namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SummonCardItem : ISummonItem
{
	public readonly IConfigCard ConfigCard; //Field offset: 0x10

	public SummonCardItem(IConfigCard configCard) { }

	public virtual string ToString() { }

}

