using System.Collections.Generic;

namespace BlackDeck.Data;

internal static class DataMissionsUtils
{
	internal static DataRootModelMissions GenerateMissions(IConfig contextConfig)
	{
		return null;
	}

	internal static DataRootModelLiveOps GenerateLiveOps(IConfig contextConfig, IGameRandom random)
	{
		return null;
	}

	internal static DataModelMission GenerateMission(IConfigMission configMission)
	{
		return null;
	}

	internal static void CheckIsAvailableAll(IDataRootModelMissions missions)
	{
	}

	internal static bool IsLiveOpsMission(MissionTrigger trigger)
	{
		return false;
	}

	private static bool CheckLiveOpsMission(IDataPlayer dataPlayer, DataFeatureLiveOps featureLiveOps, IConfigMission mission, out string eventId)
	{
		eventId = null;
		return false;
	}

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, MissionTrigger trigger, int count, IGameRandom random, IGameTime time, DataMissionConditions conditions = null)
	{
		return false;
	}

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMissionWithoutOverflow(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMission(IDataRequestContext context, List<IDataEventBase> events, DataRootModelMissions dataMissions, Dictionary<string, int> idToOverFlowMap, DataModelMission triggerMission, int playerRank, MissionTrigger trigger, int count, DataMissionConditions conditions, DataFeatureLiveOps featureLiveOps, DataFeatureMissions featureMissions, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMissionFightArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool haveDeadCards, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMissionFightCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int level, int chapter, int difficulty, int minCardLevel, int stars, bool haveDeadCards, bool autoBattle, bool isWin, bool isFullDeck, int foil_1_Cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMissionFightTower(IDataRequestContext context, List<IDataEventBase> events, int count, int startFloor, int currentFloor, int enemyDefeatAmount, int foil_1_Cards, int maxFloor, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerMissionFightDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int dungeonLevel, bool haveDeadCards, bool autoBattle, bool isWin, int foil_1_Cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerChangeNickName(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerChangeAvatar(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerConnectToSocial(IDataRequestContext context, List<IDataEventBase> events, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerSetFavoriteCard(IDataRequestContext context, List<IDataEventBase> events, bool isAdd, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerFuseCard(IDataRequestContext context, List<IDataEventBase> events, int count, string fusionID, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerMissionSummonCard(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, string summonType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainStar(IDataRequestContext context, List<IDataEventBase> events, int count, int difficulty, int level, int chapter, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainCard(IDataRequestContext context, List<IDataEventBase> events, int count, int starsCount, ConfigEnums.AttackTypes attackType, ConfigEnums.RarityType rarityType, int ascension, ConfigEnums.CardTypes cardType, bool isNewCard, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resourceType, string sourceId, IGameRandom random, IGameTime time)
	{
		return false;
	}

	private static (ConfigEnums.SoulStoneType, int) GetSoulstoneInfo(ConfigEnums.ResourceType resourceType)
	{
		return default;
	}

	public static bool TriggerGainArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, int campaignLevel, int campaignChapter, int difficulty, string dungeonId, IDataModelEquipment artifact, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerPromoteLeague(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerDefendArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool isWin, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerEquipCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment artifact, IDataModelCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerUseEnergy(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameMode mode, bool autoBattle, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerBuyMarket(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameItemType gameItemType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerSacrifice(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.SacrificeTargetType mode, IDataModelCard card, IDeckCard sacrificeCard, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerUpgradeArtifact(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelEquipment equipment, bool resultIsSuccess, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool GainMedal(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resource, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardToDeck(IDataRequestContext context, List<IDataEventBase> events, IDeckCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardToDefence(IDataRequestContext context, List<IDataEventBase> events, IDataModelCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerBuyGreatHall(IDataRequestContext context, List<IDataEventBase> events, ConfigEnums.FractionType fractionType, int level, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardAscend(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard configCard, int upgradeCardAscension, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerMixSoulstone(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.ResourceType resourceType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool IsKillUnitsMission(IDataRequestContext context, List<IDataEventBase> events, ConfigEnums.GameMode gameMode, IReadOnlyList<IBattleDataDeadResult> deadEnemyCards, bool isWin, IGameRandom random, IGameTime time)
	{
		return false;
	}

	private static bool TriggerKillUnit(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.GameMode gameMode, IBattleDataDeadResult deadResult, bool isWin, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerEvolveCard(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardRank, IConfigCard configCard, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerUpgradeAbility(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType rarityType, bool useBook, ConfigEnums.AttackTypes attackType, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int upgradeCardLevel, bool inFight, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IConfigCard configCard, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardGainExp(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType upgradeCardRarityType, int upgradeCardLevel, ConfigEnums.AttackTypes attackType, bool inFight, ConfigEnums.CardTypes cardType, bool isCardSacrifice, bool isBottleSacrifice, bool isSparringPit, int rank, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerUseExpBoost(IDataRequestContext context, List<IDataEventBase> events, int count, ConfigEnums.RarityType rarityType, ConfigEnums.ResourceType resourceType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerDealDamageBoss(IDataRequestContext context, List<IDataEventBase> events, int damageCout, int bossNumber, int attackType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerEventScore(IDataRequestContext context, List<IDataEventBase> events, int count, string eventId, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerFoilCard(IDataRequestContext context, List<IDataEventBase> events, int count, IDataModelCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerApplyEffectArena(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerApplyEffectCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int chapter, int difficulty, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerApplyEffectDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, IReadOnlyList<IBattleDataCardEffect> appliedEffects, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerApplyEffectTower(IDataRequestContext context, List<IDataEventBase> events, int count, IReadOnlyList<IBattleDataCardEffect> appliedEffects, int stage, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardInArena(IDataRequestContext context, List<IDataEventBase> events, int count, DataTypes.Leagues league, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardInCampaign(IDataRequestContext context, List<IDataEventBase> events, int count, List<IDataModelCard> cards, int stage, int chapter, int difficulty, int stars, bool win, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardInDungeon(IDataRequestContext context, List<IDataEventBase> events, int count, string dungeonId, int stage, bool win, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerCardInTower(IDataRequestContext context, List<IDataEventBase> events, int count, int stage, int result, List<IDataModelCard> cards, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerJoinGuild(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerRequestGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerSendGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerReceiveGuildHelp(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard card, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerFightGuildBoss(IDataRequestContext context, List<IDataEventBase> events, int count, string bossId, int stage, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerBuyGuildShop(IDataRequestContext context, List<IDataEventBase> events, int count, IGameRandom random, IGameTime time)
	{
		return false;
	}

	internal static bool TriggerOnCreate(IDataRequestContext context, List<IDataEventBase> events, DataModelMission mission, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainGodsFragment(IDataRequestContext context, List<IDataEventBase> events, int count, IConfigCard cardConfig, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGodsLevelUp(IDataRequestContext context, List<IDataEventBase> events, int count, int level, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGodsRankUp(IDataRequestContext context, List<IDataEventBase> events, int count, int rank, ConfigEnums.CardTypes cardType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerSummonGods(IDataRequestContext context, List<IDataEventBase> events, int count, string summonType, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerTraitCard(IDataRequestContext context, List<IDataEventBase> events, int count, int traitLevel, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainSoftCurrency(IDataRequestContext context, List<IDataEventBase> events, string softCurrencyId, int count, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerGainSkin(IDataRequestContext context, List<IDataEventBase> events, IConfigCard configCard, ConfigEnums.RarityType skinRarity, int count, IGameRandom random, IGameTime time)
	{
		return false;
	}

	public static bool TriggerLevelUpSkin(IDataRequestContext context, List<IDataEventBase> events, int level, IConfigCard configCard, ConfigEnums.RarityType skinRarity, int count, IGameRandom random, IGameTime time)
	{
		return false;
	}
}
