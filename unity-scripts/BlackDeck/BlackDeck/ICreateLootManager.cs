using System.Collections.Generic;

namespace BlackDeck;

public interface ICreateLootManager
{
	IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount);

	List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true);

	List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides = null);

	List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, ConfigEnums.GameItemType itemType, bool limitedLoot, int limit);

	IReadOnlyList<IDataModelItem> GetLeagueReward(DataTypes.Leagues league, IGameRandom random);

	IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers);

	IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards);

	IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards);
}
