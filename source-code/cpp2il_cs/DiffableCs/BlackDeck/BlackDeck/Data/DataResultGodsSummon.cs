namespace BlackDeck.Data;

public sealed class DataResultGodsSummon : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<ISummonItem> SummonedItems; //Field offset: 0x18

	public DataResultGodsSummon() { }

}

