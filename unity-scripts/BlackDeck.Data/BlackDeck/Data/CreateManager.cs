using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class CreateManager : ICreateManager, ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
{
	private IDataContext _context;

	public IReadOnlyList<JsonConverter> GetConverters => null;

	public IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel)
	{
		return null;
	}

	public CreateManager(IDataRequestContext context)
	{
	}

	public IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount)
	{
		return null;
	}

	public List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random, int limit = -1, bool withChanceLoot = true)
	{
		return null;
	}

	public List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, ConfigEnums.GameItemType itemType, bool limitedLoot, int limit)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetLeagueReward(DataTypes.Leagues league, IGameRandom random)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers)
	{
		return null;
	}

	public List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides = null)
	{
		return null;
	}

	private List<IDataModelItem> GetItemsFromItemGroup(IDataLootConfig config, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides)
	{
		return null;
	}

	private List<IDataModelItem> GetItemsFromItemGroup(IGameItemGroup group, int configLimit, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides)
	{
		return null;
	}

	private HashSet<T> GetPossibleEquipmentGenerationParameters<T>(string key, ConfigEnums.WeightItemType weightType) where T : notnull
	{
		return null;
	}

	private static HashSet<T> GetPossibleEquipmentGenerationParameters<T>(IConfigItemGenerationWeight parameter) where T : notnull
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards)
	{
		return null;
	}

	private int LootSortFunc(IDataModelItem a, IDataModelItem b)
	{
		return 0;
	}

	public IDataModelProgressCampaign GetLevelProgress()
	{
		return null;
	}

	public IEventTime GetEventTime(DateTime startTime, DateTime endTime)
	{
		return null;
	}

	public void RemoveAllItems(ref IReadOnlyList<IDataModelItem> items, ConfigEnums.GameItemType type)
	{
	}

	private static void RemoveAllItems(ref List<DataModelItem> items, ConfigEnums.GameItemType type)
	{
	}

	public List<IDeckCard> GetCardsFromFuseId(string fuseId)
	{
		return null;
	}

	public IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck)
	{
		return null;
	}

	public ITowerCheckpointProgress GetTowerProgress(int startFloor)
	{
		return null;
	}

	public IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults)
	{
		return null;
	}

	public IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects)
	{
		return null;
	}
}
