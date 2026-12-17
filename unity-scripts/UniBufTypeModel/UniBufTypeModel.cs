using System;
using System.Collections.Generic;
using BlackDeck;
using BlackDeck.Data;
using ProtoBuf;
using ProtoBuf.Meta;

public sealed class UniBufTypeModel : TypeModel
{
	private static readonly Dictionary<Type, int> knownTypes;

	private static void Write(Collection P_0, ProtoWriter P_1)
	{
	}

	private static Collection Read(Collection P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataPurchase P_0, ProtoWriter P_1)
	{
	}

	private static DataPurchase Read(DataPurchase P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelAdRewards P_0, ProtoWriter P_1)
	{
	}

	private static DataModelAdRewards Read(DataModelAdRewards P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelAdRewardsPlaceCategory P_0, ProtoWriter P_1)
	{
	}

	private static DataModelAdRewardsPlaceCategory Read(DataModelAdRewardsPlaceCategory P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelArenaGuildInfo P_0, ProtoWriter P_1)
	{
	}

	private static DataModelArenaGuildInfo Read(DataModelArenaGuildInfo P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelArenaLog P_0, ProtoWriter P_1)
	{
	}

	private static DataModelArenaLog Read(DataModelArenaLog P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelArenaPlayer P_0, ProtoWriter P_1)
	{
	}

	private static DataModelArenaPlayer Read(DataModelArenaPlayer P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelCardClass P_0, ProtoWriter P_1)
	{
	}

	private static DataModelCardClass Read(DataModelCardClass P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelCardClasses P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelCardClasses Read(DataRootModelCardClasses P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelCardSkin P_0, ProtoWriter P_1)
	{
	}

	private static DataModelCardSkin Read(DataModelCardSkin P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelCard P_0, ProtoWriter P_1)
	{
	}

	private static DataModelCard Read(DataModelCard P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelIndexEquipmentLevelUpLevel P_0, ProtoWriter P_1)
	{
	}

	private static DataModelIndexEquipmentLevelUpLevel Read(DataModelIndexEquipmentLevelUpLevel P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelIndexEquipmentLevelUp P_0, ProtoWriter P_1)
	{
	}

	private static DataModelIndexEquipmentLevelUp Read(DataModelIndexEquipmentLevelUp P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelIndexSummon P_0, ProtoWriter P_1)
	{
	}

	private static DataModelIndexSummon Read(DataModelIndexSummon P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelItem P_0, ProtoWriter P_1)
	{
	}

	private static DataModelItem Read(DataModelItem P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelLetter P_0, ProtoWriter P_1)
	{
	}

	private static DataModelLetter Read(DataModelLetter P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelMission P_0, ProtoWriter P_1)
	{
	}

	private static DataModelMission Read(DataModelMission P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelProgressCampaign P_0, ProtoWriter P_1)
	{
	}

	private static DataModelProgressCampaign Read(DataModelProgressCampaign P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelActivityReward P_0, ProtoWriter P_1)
	{
	}

	private static DataModelActivityReward Read(DataModelActivityReward P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelRewardsDaily P_0, ProtoWriter P_1)
	{
	}

	private static DataModelRewardsDaily Read(DataModelRewardsDaily P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelShopPack P_0, ProtoWriter P_1)
	{
	}

	private static DataModelShopPack Read(DataModelShopPack P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelSparringPitSlot P_0, ProtoWriter P_1)
	{
	}

	private static DataModelSparringPitSlot Read(DataModelSparringPitSlot P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelDeck P_0, ProtoWriter P_1)
	{
	}

	private static DataModelDeck Read(DataModelDeck P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelProgressDungeon P_0, ProtoWriter P_1)
	{
	}

	private static DataModelProgressDungeon Read(DataModelProgressDungeon P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelProgressDungeonStage P_0, ProtoWriter P_1)
	{
	}

	private static DataModelProgressDungeonStage Read(DataModelProgressDungeonStage P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelEquipment P_0, ProtoWriter P_1)
	{
	}

	private static DataModelEquipment Read(DataModelEquipment P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildBoss P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildBoss Read(DataModelGuildBoss P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildBossChest P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildBossChest Read(DataModelGuildBossChest P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildBossDifficulty P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildBossDifficulty Read(DataModelGuildBossDifficulty P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildDonation P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildDonation Read(DataModelGuildDonation P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildWarDailyReward P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildWarDailyReward Read(DataModelGuildWarDailyReward P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildWarSeasonReward P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildWarSeasonReward Read(DataModelGuildWarSeasonReward P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelBattlePass P_0, ProtoWriter P_1)
	{
	}

	private static DataModelBattlePass Read(DataModelBattlePass P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelBotsState P_0, ProtoWriter P_1)
	{
	}

	private static DataModelBotsState Read(DataModelBotsState P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelLiveOps P_0, ProtoWriter P_1)
	{
	}

	private static DataModelLiveOps Read(DataModelLiveOps P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelLiveOpsBot P_0, ProtoWriter P_1)
	{
	}

	private static DataModelLiveOpsBot Read(DataModelLiveOpsBot P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTempleRaiding P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTempleRaiding Read(DataModelTempleRaiding P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTempleRaidingItem P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTempleRaidingItem Read(DataModelTempleRaidingItem P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelMarketLootItem P_0, ProtoWriter P_1)
	{
	}

	private static DataModelMarketLootItem Read(DataModelMarketLootItem P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelMarketSlot P_0, ProtoWriter P_1)
	{
	}

	private static DataModelMarketSlot Read(DataModelMarketSlot P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOfferActive P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOfferActive Read(DataModelOfferActive P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOfferInactive P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOfferInactive Read(DataModelOfferInactive P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOffersCooldown P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOffersCooldown Read(DataModelOffersCooldown P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOffersStarterState P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOffersStarterState Read(DataModelOffersStarterState P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOffersStatistics P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOffersStatistics Read(DataModelOffersStatistics P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOffersStats P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOffersStats Read(DataModelOffersStats P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOfferTrigger P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOfferTrigger Read(DataModelOfferTrigger P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataOffersStateWeight P_0, ProtoWriter P_1)
	{
	}

	private static DataOffersStateWeight Read(DataOffersStateWeight P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(PackageGenerateLoot P_0, ProtoWriter P_1)
	{
	}

	private static PackageGenerateLoot Read(PackageGenerateLoot P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTowerLoot P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTowerLoot Read(DataModelTowerLoot P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTrait P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTrait Read(DataModelTrait P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelDecksBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelDecksBefore Read(DataModelDecksBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelFragmentSummonBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelFragmentSummonBefore Read(DataModelFragmentSummonBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelFuseBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelFuseBefore Read(DataModelFuseBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGodsBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGodsBefore Read(DataModelGodsBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildBossesBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildBossesBefore Read(DataModelGuildBossesBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildsBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildsBefore Read(DataModelGuildsBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelGuildWarsBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelGuildWarsBefore Read(DataModelGuildWarsBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelMarketBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelMarketBefore Read(DataModelMarketBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelOffersStateBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelOffersStateBefore Read(DataModelOffersStateBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTimersBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTimersBefore Read(DataModelTimersBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelTowerBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataModelTowerBefore Read(DataModelTowerBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelInfoBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelInfoBefore Read(DataRootModelInfoBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelLevelsBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelLevelsBefore Read(DataRootModelLevelsBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelMainBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelMainBefore Read(DataRootModelMainBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelOffersBefore P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelOffersBefore Read(DataRootModelOffersBefore P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataModelFuseElement P_0, ProtoWriter P_1)
	{
	}

	private static DataModelFuseElement Read(DataModelFuseElement P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelActivityRewards P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelActivityRewards Read(DataRootModelActivityRewards P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelArena P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelArena Read(DataRootModelArena P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelArenaInfo P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelArenaInfo Read(DataRootModelArenaInfo P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelBaseDecks P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelBaseDecks Read(DataRootModelBaseDecks P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelBattlePuzzle P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelBattlePuzzle Read(DataRootModelBattlePuzzle P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelCampaign P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelCampaign Read(DataRootModelCampaign P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelCards P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelCards Read(DataRootModelCards P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelCardSkins P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelCardSkins Read(DataRootModelCardSkins P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelDeckInfo P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelDeckInfo Read(DataRootModelDeckInfo P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelDungeons P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelDungeons Read(DataRootModelDungeons P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelEquipments P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelEquipments Read(DataRootModelEquipments P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelFeature P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelFeature Read(DataRootModelFeature P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelFragmentSummon P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelFragmentSummon Read(DataRootModelFragmentSummon P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelFuse P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelFuse Read(DataRootModelFuse P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGemMine P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGemMine Read(DataRootModelGemMine P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGods P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGods Read(DataRootModelGods P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGodsDecks P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGodsDecks Read(DataRootModelGodsDecks P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuildBosses P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuildBosses Read(DataRootModelGuildBosses P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuildChat P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuildChat Read(DataRootModelGuildChat P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuildFragments P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuildFragments Read(DataRootModelGuildFragments P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuilds P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuilds Read(DataRootModelGuilds P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuildShop P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuildShop Read(DataRootModelGuildShop P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelGuildWars P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelGuildWars Read(DataRootModelGuildWars P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelIAP P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelIAP Read(DataRootModelIAP P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelInfo P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelInfo Read(DataRootModelInfo P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelLevels P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelLevels Read(DataRootModelLevels P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelLiveOps P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelLiveOps Read(DataRootModelLiveOps P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelMail P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelMail Read(DataRootModelMail P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelMain P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelMain Read(DataRootModelMain P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelMarket P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelMarket Read(DataRootModelMarket P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelMissions P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelMissions Read(DataRootModelMissions P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelNotifications P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelNotifications Read(DataRootModelNotifications P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelOffers P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelOffers Read(DataRootModelOffers P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelOffersSegments P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelOffersSegments Read(DataRootModelOffersSegments P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelOffersState P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelOffersState Read(DataRootModelOffersState P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelOfferwall P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelOfferwall Read(DataRootModelOfferwall P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelPlayer P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelPlayer Read(DataRootModelPlayer P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelResources P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelResources Read(DataRootModelResources P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelRewards P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelRewards Read(DataRootModelRewards P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelSeeds P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelSeeds Read(DataRootModelSeeds P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelSettings P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelSettings Read(DataRootModelSettings P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelShop P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelShop Read(DataRootModelShop P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelSparringPit P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelSparringPit Read(DataRootModelSparringPit P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelStatistics P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelStatistics Read(DataRootModelStatistics P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelSubscription P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelSubscription Read(DataRootModelSubscription P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelTimers P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelTimers Read(DataRootModelTimers P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelTower P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelTower Read(DataRootModelTower P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelTownHall P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelTownHall Read(DataRootModelTownHall P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelTraits P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelTraits Read(DataRootModelTraits P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(DataRootModelTutorial P_0, ProtoWriter P_1)
	{
	}

	private static DataRootModelTutorial Read(DataRootModelTutorial P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(CollectionManifest.ManifestData P_0, ProtoWriter P_1)
	{
	}

	private static CollectionManifest.ManifestData Read(CollectionManifest.ManifestData P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelItem> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelItem> Read(List<DataModelItem> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, int> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, int> Read(IDictionary<string, int> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, DataModelAdRewardsPlaceCategory> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, DataModelAdRewardsPlaceCategory> Read(IDictionary<string, DataModelAdRewardsPlaceCategory> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, int> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, int> Read(IDictionary<int, int> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelCard> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelCard> Read(List<DataModelCard> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelCardClass> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelCardClass> Read(List<DataModelCardClass> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelTrait> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelTrait> Read(List<DataModelTrait> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, List<NetworkPlayerDeckCardSkin>> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, List<NetworkPlayerDeckCardSkin>> Read(Dictionary<string, List<NetworkPlayerDeckCardSkin>> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IList<int> P_0, ProtoWriter P_1)
	{
	}

	private static IList<int> Read(IList<int> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelEquipment> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelEquipment> Read(List<DataModelEquipment> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelIndexEquipmentLevelUpLevel> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelIndexEquipmentLevelUpLevel> Read(List<DataModelIndexEquipmentLevelUpLevel> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<string> P_0, ProtoWriter P_1)
	{
	}

	private static List<string> Read(List<string> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelProgressDungeonStage> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelProgressDungeonStage> Read(List<DataModelProgressDungeonStage> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, DataModelGuildBossDifficulty> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, DataModelGuildBossDifficulty> Read(IDictionary<int, DataModelGuildBossDifficulty> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelGuildBossChest> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelGuildBossChest> Read(List<DataModelGuildBossChest> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelLiveOpsBot> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelLiveOpsBot> Read(List<DataModelLiveOpsBot> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<bool> P_0, ProtoWriter P_1)
	{
	}

	private static List<bool> Read(List<bool> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelTempleRaidingItem> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelTempleRaidingItem> Read(List<DataModelTempleRaidingItem> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, DataModelDeck> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, DataModelDeck> Read(IDictionary<string, DataModelDeck> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, DataModelFuseElement> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, DataModelFuseElement> Read(IDictionary<string, DataModelFuseElement> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, int> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, int> Read(Dictionary<string, int> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelDeck> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelDeck> Read(Dictionary<string, DataModelDeck> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, bool> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, bool> Read(Dictionary<string, bool> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, DataModelGuildBoss> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, DataModelGuildBoss> Read(IDictionary<int, DataModelGuildBoss> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IList<string> P_0, ProtoWriter P_1)
	{
	}

	private static IList<string> Read(IList<string> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelGuildDonation> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelGuildDonation> Read(Dictionary<string, DataModelGuildDonation> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, long> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, long> Read(Dictionary<string, long> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelGuildWarDailyReward> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelGuildWarDailyReward> Read(List<DataModelGuildWarDailyReward> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelGuildWarSeasonReward> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelGuildWarSeasonReward> Read(List<DataModelGuildWarSeasonReward> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelMarketSlot> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelMarketSlot> Read(List<DataModelMarketSlot> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelOfferActive> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelOfferActive> Read(List<DataModelOfferActive> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelOfferTrigger> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelOfferTrigger> Read(List<DataModelOfferTrigger> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataOffersStateWeight> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataOffersStateWeight> Read(Dictionary<string, DataOffersStateWeight> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelOffersCooldown> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelOffersCooldown> Read(Dictionary<string, DataModelOffersCooldown> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, long> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, long> Read(IDictionary<string, long> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelOffersStatistics> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelOffersStatistics> Read(Dictionary<string, DataModelOffersStatistics> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelOfferInactive> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelOfferInactive> Read(List<DataModelOfferInactive> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, long> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, long> Read(IDictionary<int, long> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<int, DataModelTowerLoot> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<int, DataModelTowerLoot> Read(Dictionary<int, DataModelTowerLoot> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<int, int> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<int, int> Read(Dictionary<int, int> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, bool> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, bool> Read(IDictionary<int, bool> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<int, bool> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<int, bool> Read(Dictionary<int, bool> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelProgressCampaign> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelProgressCampaign> Read(List<DataModelProgressCampaign> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelProgressDungeon> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelProgressDungeon> Read(Dictionary<string, DataModelProgressDungeon> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelActivityReward> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelActivityReward> Read(List<DataModelActivityReward> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelLetter> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelLetter> Read(List<DataModelLetter> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelShopPack> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelShopPack> Read(List<DataModelShopPack> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelSparringPitSlot> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelSparringPitSlot> Read(List<DataModelSparringPitSlot> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<string, string> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<string, string> Read(IDictionary<string, string> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(IDictionary<int, string> P_0, ProtoWriter P_1)
	{
	}

	private static IDictionary<int, string> Read(IDictionary<int, string> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelArenaLog> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelArenaLog> Read(List<DataModelArenaLog> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelArenaPlayer> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelArenaPlayer> Read(List<DataModelArenaPlayer> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelIndexSummon> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelIndexSummon> Read(List<DataModelIndexSummon> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelCardSkin> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelCardSkin> Read(List<DataModelCardSkin> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataPurchase> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataPurchase> Read(List<DataPurchase> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelLiveOps> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelLiveOps> Read(Dictionary<string, DataModelLiveOps> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, DataModelBotsState> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, DataModelBotsState> Read(Dictionary<string, DataModelBotsState> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelMission> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelMission> Read(List<DataModelMission> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(List<DataModelRewardsDaily> P_0, ProtoWriter P_1)
	{
	}

	private static List<DataModelRewardsDaily> Read(List<DataModelRewardsDaily> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(Dictionary<string, ulong> P_0, ProtoWriter P_1)
	{
	}

	private static Dictionary<string, ulong> Read(Dictionary<string, ulong> P_0, ProtoReader P_1)
	{
		return null;
	}

	private static void Write(KeyValuePair<string, int> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, int> Read(KeyValuePair<string, int> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelAdRewardsPlaceCategory> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelAdRewardsPlaceCategory> Read(KeyValuePair<string, DataModelAdRewardsPlaceCategory> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, int> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, int> Read(KeyValuePair<int, int> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, List<NetworkPlayerDeckCardSkin>> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, List<NetworkPlayerDeckCardSkin>> Read(KeyValuePair<string, List<NetworkPlayerDeckCardSkin>> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, DataModelGuildBossDifficulty> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, DataModelGuildBossDifficulty> Read(KeyValuePair<int, DataModelGuildBossDifficulty> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelDeck> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelDeck> Read(KeyValuePair<string, DataModelDeck> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelFuseElement> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelFuseElement> Read(KeyValuePair<string, DataModelFuseElement> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, bool> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, bool> Read(KeyValuePair<string, bool> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, DataModelGuildBoss> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, DataModelGuildBoss> Read(KeyValuePair<int, DataModelGuildBoss> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelGuildDonation> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelGuildDonation> Read(KeyValuePair<string, DataModelGuildDonation> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, long> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, long> Read(KeyValuePair<string, long> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataOffersStateWeight> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataOffersStateWeight> Read(KeyValuePair<string, DataOffersStateWeight> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelOffersCooldown> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelOffersCooldown> Read(KeyValuePair<string, DataModelOffersCooldown> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelOffersStatistics> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelOffersStatistics> Read(KeyValuePair<string, DataModelOffersStatistics> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, long> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, long> Read(KeyValuePair<int, long> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, DataModelTowerLoot> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, DataModelTowerLoot> Read(KeyValuePair<int, DataModelTowerLoot> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, bool> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, bool> Read(KeyValuePair<int, bool> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelProgressDungeon> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelProgressDungeon> Read(KeyValuePair<string, DataModelProgressDungeon> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, string> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, string> Read(KeyValuePair<string, string> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<int, string> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<int, string> Read(KeyValuePair<int, string> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelLiveOps> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelLiveOps> Read(KeyValuePair<string, DataModelLiveOps> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, DataModelBotsState> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, DataModelBotsState> Read(KeyValuePair<string, DataModelBotsState> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(KeyValuePair<string, ulong> P_0, ProtoWriter P_1)
	{
	}

	private static KeyValuePair<string, ulong> Read(KeyValuePair<string, ulong> P_0, ProtoReader P_1)
	{
		return default;
	}

	private static void Write(NetworkPlayerDeckCardSkin P_0, ProtoWriter P_1)
	{
	}

	private static NetworkPlayerDeckCardSkin Read(NetworkPlayerDeckCardSkin P_0, ProtoReader P_1)
	{
		return null;
	}

	protected new int GetKeyImpl(Type P_0)
	{
		return 0;
	}

	protected internal new void Serialize(int P_0, object P_1, ProtoWriter P_2)
	{
	}

	protected internal new object Deserialize(int P_0, object P_1, ProtoReader P_2)
	{
		return null;
	}

	static object _178(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _179(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _180(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _181(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _182(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _183(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _184(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _185(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _186(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _187(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _188(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _189(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _190(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _191(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _192(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _193(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _194(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _195(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _196(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _197(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _198(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _199(object P_0, ProtoReader P_1)
	{
		return null;
	}

	static object _200(object P_0, ProtoReader P_1)
	{
		return null;
	}
}
