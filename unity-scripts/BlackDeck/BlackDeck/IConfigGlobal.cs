using System.Collections.Generic;
using BlackDeck.Config;

namespace BlackDeck;

public interface IConfigGlobal
{
	bool Complete { get; }

	IConfigMain Main { get; }

	IConfigData Data { get; }

	IConfigTags ConfigTags { get; }

	IConfigTribes ConfigTribes { get; }

	IConfigAI AI { get; }

	IConfigDailyRewards DailyRewards { get; }

	IConfigActivityRewards ActivityRewards { get; }

	IConfigDailyEvents DailyEvents { get; }

	IConfigLoot Loot { get; }

	IConfigOffersData OffersData { get; }

	IConfigPVP PVP { get; }

	IConfigShopPacks ShopPacks { get; }

	IConfigSummon Summon { get; }

	IConfigCardUpgrade CardUpgrade { get; }

	IConfigDataSegments SegmentsConfig { get; }

	IConfigEquipment ConfigEquipment { get; }

	ILootPackages LootPackages { get; }

	IConfigRankLocks RankLocks { get; }

	IConfigMiniGames MiniGames { get; }

	IConfigGodsSummon GodsSummon { get; }

	IConfigCards Bosses { get; }

	IConfigCards Heroes { get; }

	IConfigCards Units { get; }

	IConfigCards Transformations { get; }

	IConfigCards CampaignSpecialUnits { get; }

	IConfigCards TowerSpecialUnits { get; }

	IConfigCards GodCards { get; }

	IConfigCards AltarCards { get; }

	IConfigAbilities Abilities { get; }

	IConfigCampaign Campaign { get; }

	IConfigDungeons Dungeons { get; }

	IConfigMissions MissionsConfigs { get; }

	IReadOnlyList<IConfigTutorialStage> TutorialStages { get; }

	IConfigGameData GameData { get; }

	IConfigTownHall TownHall { get; }

	IPassiveIncomeBuildingsConfig PassiveIncomeBuildings { get; }

	IConfigMarket Market { get; }

	IConfigNotifications ConfigNotifications { get; }

	IFragmentSummonConfig FragmentSummon { get; }

	IConfigFusion Fuse { get; }

	IConfigLoreViewRewards LoreViewRewards { get; }

	IConfigLiveOps LiveOpsConfig { get; }

	IConfigAdRewards AdRewards { get; }

	IConfigAdInterstitial AdInterstitial { get; }

	IAntiCheatConfig AntiCheatConfig { get; }

	IAntiCheatIntervalConfig AntiCheatIntervalConfig { get; }

	IConfigFoil ConfigFoil { get; }

	IConfigGuilds ConfigGuilds { get; }

	IConfigDecks ConfigDecks { get; }

	IConfigBeta ConfigBeta { get; }

	IConfigTextInputValidator ConfigTextInputValidator { get; }

	IConfigWheelOfFortune WheelOfFortune { get; }

	IConfigRemoteAssets RemoteAssets { get; }

	IConfigSubscribe Subscriptions { get; }

	IConfigLuckyBoard LuckyBoard { get; }

	IConfigAvatars Avatars { get; }

	IConfigCompensations Compensations { get; }

	IConfigGods Gods { get; }

	IConfigGodsUpgrade GodsUpgrade { get; }

	IConfigGodsUpgrade AltarsUpgrade { get; }

	IConfigTraits Traits { get; }

	IConfigConverter Converter { get; }

	IConfigSoftCurrency SoftCurrency { get; }

	ICodeContainerJint CodeContainerJint { get; }

	IConfigCardSkins CardSkins { get; }
}
