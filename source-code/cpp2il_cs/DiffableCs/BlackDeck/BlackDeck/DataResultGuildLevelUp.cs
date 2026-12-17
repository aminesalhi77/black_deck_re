namespace BlackDeck;

public sealed class DataResultGuildLevelUp : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18
	public int NewShopSlotsCount; //Field offset: 0x20

	public DataResultGuildLevelUp() { }

}

