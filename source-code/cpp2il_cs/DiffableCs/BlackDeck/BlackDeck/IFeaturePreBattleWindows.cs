namespace BlackDeck;

[NullableContext(1)]
public interface IFeaturePreBattleWindows : IFeature
{

	public event Action<Int32> OnChangeCampaignDifficulty
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IConfigCampaign ConfigCampaign
	{
		 get { } //Length: 0
	}

	public IConfigDungeons ConfigDungeons
	{
		 get { } //Length: 0
	}

	public int GetCurrentEpisode
	{
		 get { } //Length: 0
	}

	public int GetCurrentLevel
	{
		 get { } //Length: 0
	}

	public int GetSkipTicketCount
	{
		 get { } //Length: 0
	}

	public Color GetSkipTicketTextColor
	{
		 get { } //Length: 0
	}

	public int LastEpisodeCampaignEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastEpisodeDungeonsEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastLevelCampaignEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastLevelDungeonsEntered
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LastOpenEpisodeCampaign
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnChangeCampaignDifficulty(Action<Int32> value) { }

	public void BuyOpenDungeon(string dungeonId) { }

	public bool CampaignNewEpisodeUnlocked() { }

	public IConfigCampaign get_ConfigCampaign() { }

	public IConfigDungeons get_ConfigDungeons() { }

	public int get_GetCurrentEpisode() { }

	public int get_GetCurrentLevel() { }

	public int get_GetSkipTicketCount() { }

	public Color get_GetSkipTicketTextColor() { }

	public int get_LastEpisodeCampaignEntered() { }

	public int get_LastEpisodeDungeonsEntered() { }

	public int get_LastLevelCampaignEntered() { }

	public int get_LastLevelDungeonsEntered() { }

	public int get_LastOpenEpisodeCampaign() { }

	public int GetCampaignChapterStars(int index, Difficult difficult) { }

	public List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public int GetCampaignLevelStars(int index, Difficult difficult) { }

	public int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public int GetCampaignLevelStatus(int index) { }

	public int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	public IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1) { }

	public IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot() { }

	public IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments) { }

	public IReadOnlyList<IDataModelItem> GetDungeonAllLoot() { }

	public ValueTuple<IConfigDungeonChapter, Int32> GetDungeonChapterById(string id) { }

	public DateTime GetDungeonEndTime(string id) { }

	public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level) { }

	public List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift) { }

	public int GetDungeonLevelStaminaCost(string dungeonId, int level) { }

	public int GetDungeonLevelStarts(string dungeonId, int level) { }

	public int GetDungeonLevelStatus(string dungeonId, int level) { }

	public int GetDungeonLevelWins(string dungeonId, int level) { }

	public DateTime GetDungeonStartTime(string id) { }

	public string GetDungeonTimer(string id) { }

	public bool GetFreeHeroSlots() { }

	public bool GetFreeUnitsSlots() { }

	public int GetHourPeriodOpenBuy(string dungeonId) { }

	public int GetLastLevelInChapter(int index) { }

	public int GetLastLevelInChapterGlobal(int index) { }

	public string GetLootId(IDataModelItem item) { }

	public int GetPriceBuyOpenDungeon(string dungeonId) { }

	public IConfigCampaignStage GetTargetDungeonStageData() { }

	public bool IsCampaignChapterActive(int index, Difficult difficult) { }

	public bool IsCampaignChapterAvailable(int index, Difficult difficult) { }

	public bool IsCampaignChapterComplete(int index, Difficult difficult) { }

	public bool IsCampaignLevelAvailable(int index, Difficult difficult) { }

	public bool IsDungeonEnable(string id) { }

	public bool IsDungeonLevelAvailable(string dungeonId, int level) { }

	public bool IsDungeonLevelSkipAvailable(string dungeonId, int level) { }

	public bool IsEnoughStamina(int cost) { }

	public bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1) { }

	[CompilerGenerated]
	public void remove_OnChangeCampaignDifficulty(Action<Int32> value) { }

	public void set_LastEpisodeCampaignEntered(int value) { }

	public void set_LastEpisodeDungeonsEntered(int value) { }

	public void set_LastLevelCampaignEntered(int value) { }

	public void set_LastLevelDungeonsEntered(int value) { }

	public bool SetUserCardsByMode(GameMode modeType) { }

	public UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true) { }

	public UniTask StartBattleGods(CancellationToken token) { }

	public UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token) { }

	public void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, GameMode mode) { }

	public void StartTestBattleGods() { }

	public void StartTestFightBattleGods() { }

	public UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token) { }

	public UniTask TryStartDungeonBattle(string id, int level, CancellationToken token) { }

}

