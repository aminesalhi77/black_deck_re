using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildLevelUp : BaseRequest<DataRequestGuildLevelUp, DataResultGuildLevelUp>
{
	public int NewGuildLevel;

	public int NewShopSlotsCount;

	[JsonConstructor]
	public DataRequestGuildLevelUp()
	{
	}

	public DataRequestGuildLevelUp(int newGuildLevel, int newShopSlotsCount)
	{
	}
}
