namespace BlackDeck;

public static class AnalyticsEventSource
{
	private static string _offerwall;

	public const string Cheat = "Cheat";

	public const string UpdateProfile = "UpdateProfile";

	public const string OnCampaignFinish = "OnCampaignFinish";

	public const string OnArenaBattleFinish = "OnArenaBattleFinish";

	public const string FinishEventBattle = "FinishEventBattle";

	public const string OnTowerCheckpointCleared = "TowerReward";

	public const string LevelUp = "LevelUp";

	public const string CardLevelUp = "CardLevelUp";

	public const string ClaimMissionReward = "ClaimMissionReward";

	public const string ClaimLiveOpsMilestoneReward = "ClaimLiveOpsMilestoneReward";

	public const string ClaimDailyReward = "ClaimDailyReward";

	public const string MissionsReset = "MissionsReset";

	public const string Summon = "Summon";

	public const string SummonLiveOps = "SummonLiveOps";

	public const string SummonGods = "SummonGods";

	public const string IAPOffer = "IAPOffer";

	public const string GemPack = "GemPack";

	public const string CoinPack = "CoinPack";

	public const string PurchaseStamina = "PurchaseStamina";

	public const string PurchaseArenaStamina = "PurchaseArenaStamina";

	public const string BuyOffer = "BuyOffer";

	public const string StaminaUpdate = "ResourceUpdate";

	public const string FreeDailyChip = "FreeDailyChip";

	public const string Purchase = "Purchase";

	public const string CampaignStart = "CampaignStart";

	public const string StartEventBattle = "StartEventBattle";

	public const string StartTowerBattle = "StartTowerBattle";

	public const string DataPurchaseTowerStaminaRequestHandler = "DataPurchaseTowerStaminaRequestHandler";

	public const string Revive = "Revive";

	public const string UpgradeCard = "UpgradeCard";

	public const string EvolveCard = "EvolveCard";

	public const string CardAbilityUpgrade = "CardAbilityUpgrade";

	public const string ConvertCard = "ConvertCard";

	public const string CardConverter = "CardConverter";

	public const string ConvertResource = "ConvertResource";

	public const string PurchaseSlot = "PurchaseSlot";

	public const string StartCraftBI = "StartCraftBI";

	public const string SkipCraftBI = "SkipCraftBI";

	public const string StopCraftBI = "StopCraftBI";

	public const string UpdateCraft = "UpdateCraft";

	public const string BuyBI = "BuyBI";

	public const string ArenaStart = "ArenaStart";

	public const string MissionsOpen = "MissionsOpen";

	public const string SkipBattleCampaign = "SkipBattleCampaign";

	public const string SkipBattleDungeon = "SkipBattleDungeon";

	public const string PurchaseSkipTicket = "PurchaseSkipTicket";

	public const string UnequipEquipment = "UnequipEquipment";

	public const string LevelUpEquipment = "LevelUpEquipment";

	public const string SellEquipments = "SellEquipments";

	public const string LuckyBoard = "LuckyBoard";

	public const string AutoBattle = "AutoBattle";

	public const string StartDungeonsBattle = "StartDungeonsBattle";

	public const string WinDungeonsBattle = "WinDungeonsBattle";

	public const string OnDungeonFinish = "OnDungeonFinish";

	public const string DungeonEnergyDailyRefresh = "DungeonDailyRefresh";

	public const string TownHall = "TownHall";

	public const string RefreshEnemies = "RefreshEnemies";

	public const string GemMine = "GemMine";

	public const string SparringPit = "SparringPit";

	public const string RefreshMarket = "RefreshMarket";

	public const string PurchaseMarketItem = "PurchaseMarketItem";

	public const string ArenaRefill = "ArenaRefill";

	public const string Fusion = "Fusion";

	public const string FragmentSummon = "FragmentSummon";

	public const string ClaimCardReward = "ClaimCardReward";

	public const string MiniGameComplete = "MiniGameComplete";

	public const string Mail = "Mail";

	public const string ClaimMail = "claim";

	public const string OnBattlePuzzleFinish = "minigame";

	public const string RewardedVideo = "rewarded_video";

	public const string AdTicket = "ad_skip_ticket";

	public const string Campaign = "Campaign";

	public const string Dungeon = "Dungeon";

	public const string CampaignAutogrind = "Campaign_autogrind";

	public const string DungeonAutogrind = "Dungeon_autogrind";

	public const string UnlockDungeon = "UnlockDungeon";

	public const string GemShop = "GemShop";

	public const string ActivityReward = "ActivityReward";

	public const string DailyMilestone = "daily_milestone";

	public const string MixSoulsSourceFormat = "mix_souls_{0}";

	public const string DailySkipTicket = "dailySkipTicket";

	public const string DailySkipTicketSubscriptionBonus = "dailySkipTicketSubscriptionBonus";

	public const string DailyAdTicketSubscriptionBonus = "dailyAdTicketSubscriptionBonus";

	public const string ChangeName = "ChangeName";

	public const string ChangeGuildName = "ChangeGuildName";

	public const string MakeFoil = "MakeFoil";

	public const string Essence = "Essence";

	public const string UpgradeCardFoil = "UpgradeCardFoil";

	public const string ResetCardFoil = "ResetCardFoil";

	public const string Migration = "Migration";

	public const string GuildCreate = "GuildCreate";

	public const string GuildFragmentsOfflineHelpClaim = "GuildFragmentsOfflineHelpClaim";

	public const string GuildFragmentsOnlineHelpReceive = "GuildFragmentsOnlineHelpReceive";

	public const string GuildFragmentsSend = "GuildFragmentsSend";

	public const string GuildFragmentsHelpReward = "GuildFragmentsHelpReward";

	public const string GuildFragmentsHelpRequestSpeedUp = "GuildFragmentsHelpRequestSpeedUp";

	public const string GuildLevelUp = "GuildLevelUp";

	public const string GuildShop = "GuildShop";

	public const string GuildQuest = "guild_quest";

	public const string GuildBoss = "guild_boss";

	public const string AdTicketSourceFormat = "AdTicket_{0}";

	public const string WheelOfFortune = "WheelOfFortune";

	public const string TempleRaiding = "TempleRaiding";

	public const string GuildBossChestClaim = "GuildBossChestClaim";

	public const string GuildBossBattleStart = "GuildBossBattleStart";

	public const string GuildBossChanged = "guild_boss_changed";

	public const string GuildWarChanged = "guild_war_changed";

	public const string Offerwall = "Offerwall";

	public const string BattlePass = "BattlePass";

	public const string BattlePassFreeReward = "free_reward";

	public const string BattlePassDefaultReward = "default_reward";

	public const string BattlePassPremiumReward = "premium_reward";

	public const string BattlePassExpPurchase = "battle_pass_xp_purchase";

	public const string GrowthFundCampaign = "GrowthFund_Campaign";

	public const string GrowthFundRank = "GrowthFund_Rank";

	public const string GrowthFundTower = "GrowthFund_Tower";

	public const string TrophyRoad = "TrophyRoad";

	public const string Season = "Season";

	public const string GuildWarBattleStart = "GuildWarBattleStart";

	public const string GuildWarDailyMvpDefenceLoot = "GuildWarDailyMvpDefenceLoot";

	public const string GuildWarDailyMvpAttackLoot = "GuildWarDailyMvpAttackLoot";

	public const string GuildWarDailyLoot = "GuildWarDailyLoot";

	public const string GuildWarWeeklyLoot = "GuildWarWeeklyLoot";

	public const string GodsLevelUp = "GodsLevelUp";

	public const string GodsPromote = "GodsPromote";

	public const string TraitsLevelUp = "TraitsLevelUp";

	public const string CardLevelCapUpgrade = "CardLevelCapUpgrade";

	public const string Tutorial = "Tutorial";

	public const string CardClassUpgrade = "CardClassUpgrade";

	public const string CardSkinUpgrade = "CardSkinUpgrade";

	public const string CardSkinReset = "CardSkinReset";
}
