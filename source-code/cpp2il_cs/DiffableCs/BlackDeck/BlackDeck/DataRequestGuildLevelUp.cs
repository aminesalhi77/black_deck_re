namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildLevelUp : BaseRequest<DataRequestGuildLevelUp, DataResultGuildLevelUp>
{
	public int NewGuildLevel; //Field offset: 0x48
	public int NewShopSlotsCount; //Field offset: 0x4C

	[JsonConstructor]
	public DataRequestGuildLevelUp() { }

	public DataRequestGuildLevelUp(int newGuildLevel, int newShopSlotsCount) { }

}

