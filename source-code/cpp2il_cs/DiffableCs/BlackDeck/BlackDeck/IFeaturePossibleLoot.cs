namespace BlackDeck;

[NullableContext(1)]
public interface IFeaturePossibleLoot : IFeature
{

	public void CombineLoot(List<IReadOnlyList`1<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem>& equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem>& resources) { }

	public void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem>& ring, out List<IDataModelItem>& necklace, out List<IDataModelItem>& banner, out List<IDataModelItem>& others) { }

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount) { }

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty) { }

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty) { }

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, GameItemType itemType) { }

	public void GetCampaignPossibleLoot(out List<IReadOnlyList`1<IDataModelItem>>& loots, int currentEpisode, int campaignDifficulty) { }

	public IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty) { }

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit) { }

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level) { }

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ResourceType resourceFilter) { }

	public IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level) { }

	public void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank) { }

	public List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items) { }

	public IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage) { }

	public UniTask InitializeLoot(CancellationToken token) { }

}

