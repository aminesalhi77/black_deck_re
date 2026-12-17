namespace BlackDeck;

[NullableContext(1)]
public interface ICreateLootManager
{

	public List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true) { }

	public List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, Int32> limitOverrides = null) { }

	public List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, GameItemType itemType, bool limitedLoot, int limit) { }

	public IReadOnlyList<IDataModelItem> GetLeagueReward(Leagues league, IGameRandom random) { }

	public IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers) { }

	public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

	public IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount) { }

	public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

}

