using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeaturePreBattleWindows : IFeature
{
	IConfigCampaign ConfigCampaign { get; }

	int GetCurrentEpisode { get; }

	int GetCurrentLevel { get; }

	int LastOpenEpisodeCampaign { get; }

	int LastEpisodeCampaignEntered { get; set; }

	int LastLevelCampaignEntered { get; set; }

	IConfigDungeons ConfigDungeons { get; }

	int LastEpisodeDungeonsEntered { get; set; }

	int LastLevelDungeonsEntered { get; set; }

	int GetSkipTicketCount { get; }

	Color GetSkipTicketTextColor { get; }

	event Action<int> OnChangeCampaignDifficulty;

	bool IsCampaignChapterComplete(int index, ConfigEnums.Difficult difficult);

	bool IsCampaignChapterAvailable(int index, ConfigEnums.Difficult difficult);

	bool IsCampaignChapterActive(int index, ConfigEnums.Difficult difficult);

	int GetCampaignChapterStars(int index, ConfigEnums.Difficult difficult);

	IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1);

	bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

	int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

	int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

	bool IsCampaignLevelAvailable(int index, ConfigEnums.Difficult difficult);

	int GetCampaignLevelStars(int index, ConfigEnums.Difficult difficult);

	int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

	int GetCampaignLevelStatus(int index);

	List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

	UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token);

	int GetLastLevelInChapterGlobal(int index);

	int GetLastLevelInChapter(int index);

	bool CampaignNewEpisodeUnlocked();

	IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments);

	IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot();

	(IConfigDungeonChapter, int) GetDungeonChapterById(string id);

	List<IDeckCard> GetDungeonEnemies(string dungeonId, int level);

	List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift);

	int GetDungeonLevelWins(string dungeonId, int level);

	int GetDungeonLevelStarts(string dungeonId, int level);

	int GetDungeonLevelStatus(string dungeonId, int level);

	bool IsDungeonLevelSkipAvailable(string dungeonId, int level);

	bool IsDungeonLevelAvailable(string dungeonId, int level);

	int GetDungeonLevelStaminaCost(string dungeonId, int level);

	IConfigCampaignStage GetTargetDungeonStageData();

	int GetPriceBuyOpenDungeon(string dungeonId);

	int GetHourPeriodOpenBuy(string dungeonId);

	void BuyOpenDungeon(string dungeonId);

	bool IsDungeonEnable(string id);

	DateTime GetDungeonStartTime(string id);

	DateTime GetDungeonEndTime(string id);

	string GetDungeonTimer(string id);

	UniTask TryStartDungeonBattle(string id, int level, CancellationToken token);

	IReadOnlyList<IDataModelItem> GetDungeonAllLoot();

	bool GetFreeUnitsSlots();

	bool GetFreeHeroSlots();

	bool IsEnoughStamina(int cost);

	bool SetUserCardsByMode(ConfigEnums.GameMode modeType);

	UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true);

	UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

	UniTask StartBattleGods(CancellationToken token);

	void StartTestBattleGods();

	void StartTestFightBattleGods();

	void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, ConfigEnums.GameMode mode);

	string GetLootId(IDataModelItem item);
}
