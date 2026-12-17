namespace BlackDeck.Config;

internal class LiveOpsSummonCardsRaw
{
	public SummonRarityType rarity; //Field offset: 0x10
	[Nullable(1)]
	public List<String> cards; //Field offset: 0x18

	public LiveOpsSummonCardsRaw() { }

}

