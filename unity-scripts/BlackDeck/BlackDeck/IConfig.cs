using System;
using System.Collections.Generic;
using BlackDeck.Config;
using Core5;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IConfig : IModule
{
	bool IsInitialize { get; }

	IConfigData Data { get; }

	IConfigCampaign Campaign { get; }

	IConfigDungeons Dungeons { get; }

	IConfigMissions Missions { get; }

	IModuleConfigCards Cards { get; }

	IReadOnlyList<IConfigTutorialStage> TutorialStages { get; }

	IConfigMain Main { get; }

	IConfigAI AI { get; }

	IConfigDailyRewards DailyRewards { get; }

	IConfigActivityRewards ActivityRewards { get; }

	IConfigDailyEvents Events { get; }

	IConfigLoot Loot { get; }

	IConfigOffersData Offers { get; }

	IConfigPVP PVP { get; }

	IConfigShopPacks ShopPacks { get; }

	IConfigSummon Summon { get; }

	IConfigCardUpgrade CardUpgrade { get; }

	IConfigGodsUpgrade GodsUpgrade { get; }

	IConfigGodsUpgrade AltarsUpgrade { get; }

	IConfigConverter Converter { get; }

	IConfigDataSegments SegmentsConfig { get; }

	IModuleConfigCreator Creator { get; }

	IConfigEquipment ConfigEquipment { get; }

	ILootPackages LootPackages { get; }

	IConfigRankLocks RankLocks { get; }

	IConfigLoreViewRewards LoreViewRewards { get; }

	IConfigMiniGames MiniGames { get; }

	IConfigGodsSummon GodsSummon { get; }

	IConfigLiveOps LiveOpsConfig { get; }

	IConfigAdRewards AdRewards { get; }

	IConfigAdInterstitial AdInterstitial { get; }

	IConfigFoil ConfigFoil { get; }

	IConfigGuilds ConfigGuilds { get; }

	IConfigGuildDonationLimits ConfigGuildDonationLimits { get; }

	IConfigGuildShop ConfigGuildShop { get; }

	IConfigGuildLevel ConfigGuildLevel { get; }

	IConfigGuildWar DefaultConfigGuildWar { get; }

	IConfigGameData GameData { get; }

	IConfigAbilities Abilities { get; }

	IConfigMarket Market { get; }

	IConfigTags Tags { get; }

	IConfigTribes Tribes { get; }

	IConfigTownHall TownHall { get; }

	IConfigFusion Fuse { get; }

	IPassiveIncomeBuildingsConfig PassiveIncomeBuildings { get; }

	IConfigNotifications ConfigNotifications { get; }

	IFragmentSummonConfig FragmentSummon { get; }

	IConfigCards Heroes { get; }

	IConfigCards Units { get; }

	IConfigCards GodCards { get; }

	IConfigCards AltarCards { get; }

	IConfigTextInputValidator ConfigTextInputValidator { get; }

	IConfigWheelOfFortune WheelOfFortune { get; }

	IConfigRemoteAssets RemoteAssets { get; }

	IConfigSubscribe SubscribeData { get; }

	IConfigLuckyBoard LuckyBoard { get; }

	IConfigAvatars Avatars { get; }

	IConfigCompensations Compensations { get; }

	IConfigGods Gods { get; }

	IConfigTraits Traits { get; }

	IConfigSoftCurrency SoftCurrency { get; }

	ICodeContainerJint CodeContainerJint { get; }

	IConfigDecks ConfigDecks { get; }

	IConfigCardSkins CardSkins { get; }

	bool IsLoad { get; }

	event Action OnInitialized;

	void Initialize(IConfigGlobal globalConfig, Func<bool> isLoad);

	UniTask Initialize(IDictionary<string, Entity> entityData);

	IConfigGuildWar GetConfigGuildWar(string shard);

	int CalculateRewardOrder(IDataModelItem item);
}
