using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeaturePossibleLoot : IFeature
{
	UniTask InitializeLoot(CancellationToken token);

	IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty);

	IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty);

	IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, ConfigEnums.GameItemType itemType);

	IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount);

	IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty);

	void GetCampaignPossibleLoot(out List<IReadOnlyList<IDataModelItem>> loots, int currentEpisode, int campaignDifficulty);

	IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level);

	IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ConfigEnums.ResourceType resourceFilter);

	IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit);

	IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level);

	IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage);

	void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank);

	List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items);

	void CombineLoot(List<IReadOnlyList<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem> equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem> resources);

	void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem> ring, out List<IDataModelItem> necklace, out List<IDataModelItem> banner, out List<IDataModelItem> others);
}
