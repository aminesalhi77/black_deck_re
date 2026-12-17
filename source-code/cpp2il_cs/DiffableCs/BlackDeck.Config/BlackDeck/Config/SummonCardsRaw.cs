namespace BlackDeck.Config;

internal class SummonCardsRaw
{
	public RarityType rarity; //Field offset: 0x10
	[Nullable(1)]
	public List<String> cards; //Field offset: 0x18

	public SummonCardsRaw() { }

}

