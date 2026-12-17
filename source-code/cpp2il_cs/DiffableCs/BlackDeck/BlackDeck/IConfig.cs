namespace BlackDeck;

[NullableContext(1)]
public interface IConfig : IModule
{

	public event Action OnInitialized
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IConfigAbilities Abilities
	{
		 get { } //Length: 0
	}

	public IConfigActivityRewards ActivityRewards
	{
		 get { } //Length: 0
	}

	public IConfigAdInterstitial AdInterstitial
	{
		 get { } //Length: 0
	}

	public IConfigAdRewards AdRewards
	{
		 get { } //Length: 0
	}

	public IConfigAI AI
	{
		 get { } //Length: 0
	}

	public IConfigCards AltarCards
	{
		 get { } //Length: 0
	}

	public IConfigGodsUpgrade AltarsUpgrade
	{
		 get { } //Length: 0
	}

	public IConfigAvatars Avatars
	{
		 get { } //Length: 0
	}

	public IConfigCampaign Campaign
	{
		 get { } //Length: 0
	}

	public IModuleConfigCards Cards
	{
		 get { } //Length: 0
	}

	public IConfigCardSkins CardSkins
	{
		 get { } //Length: 0
	}

	public IConfigCardUpgrade CardUpgrade
	{
		 get { } //Length: 0
	}

	public ICodeContainerJint CodeContainerJint
	{
		 get { } //Length: 0
	}

	public IConfigCompensations Compensations
	{
		 get { } //Length: 0
	}

	public IConfigDecks ConfigDecks
	{
		 get { } //Length: 0
	}

	public IConfigEquipment ConfigEquipment
	{
		 get { } //Length: 0
	}

	public IConfigFoil ConfigFoil
	{
		 get { } //Length: 0
	}

	public IConfigGuildDonationLimits ConfigGuildDonationLimits
	{
		 get { } //Length: 0
	}

	public IConfigGuildLevel ConfigGuildLevel
	{
		 get { } //Length: 0
	}

	public IConfigGuilds ConfigGuilds
	{
		 get { } //Length: 0
	}

	public IConfigGuildShop ConfigGuildShop
	{
		 get { } //Length: 0
	}

	public IConfigNotifications ConfigNotifications
	{
		 get { } //Length: 0
	}

	public IConfigTextInputValidator ConfigTextInputValidator
	{
		 get { } //Length: 0
	}

	public IConfigConverter Converter
	{
		 get { } //Length: 0
	}

	public IModuleConfigCreator Creator
	{
		 get { } //Length: 0
	}

	public IConfigDailyRewards DailyRewards
	{
		 get { } //Length: 0
	}

	public IConfigData Data
	{
		 get { } //Length: 0
	}

	public IConfigGuildWar DefaultConfigGuildWar
	{
		 get { } //Length: 0
	}

	public IConfigDungeons Dungeons
	{
		 get { } //Length: 0
	}

	public IConfigDailyEvents Events
	{
		 get { } //Length: 0
	}

	public IFragmentSummonConfig FragmentSummon
	{
		 get { } //Length: 0
	}

	public IConfigFusion Fuse
	{
		 get { } //Length: 0
	}

	public IConfigGameData GameData
	{
		 get { } //Length: 0
	}

	public IConfigCards GodCards
	{
		 get { } //Length: 0
	}

	public IConfigGods Gods
	{
		 get { } //Length: 0
	}

	public IConfigGodsSummon GodsSummon
	{
		 get { } //Length: 0
	}

	public IConfigGodsUpgrade GodsUpgrade
	{
		 get { } //Length: 0
	}

	public IConfigCards Heroes
	{
		 get { } //Length: 0
	}

	public bool IsInitialize
	{
		 get { } //Length: 0
	}

	public bool IsLoad
	{
		 get { } //Length: 0
	}

	public IConfigLiveOps LiveOpsConfig
	{
		 get { } //Length: 0
	}

	public IConfigLoot Loot
	{
		 get { } //Length: 0
	}

	public ILootPackages LootPackages
	{
		 get { } //Length: 0
	}

	public IConfigLoreViewRewards LoreViewRewards
	{
		 get { } //Length: 0
	}

	public IConfigLuckyBoard LuckyBoard
	{
		 get { } //Length: 0
	}

	public IConfigMain Main
	{
		 get { } //Length: 0
	}

	public IConfigMarket Market
	{
		 get { } //Length: 0
	}

	public IConfigMiniGames MiniGames
	{
		 get { } //Length: 0
	}

	public IConfigMissions Missions
	{
		 get { } //Length: 0
	}

	public IConfigOffersData Offers
	{
		 get { } //Length: 0
	}

	public IPassiveIncomeBuildingsConfig PassiveIncomeBuildings
	{
		 get { } //Length: 0
	}

	public IConfigPVP PVP
	{
		 get { } //Length: 0
	}

	public IConfigRankLocks RankLocks
	{
		 get { } //Length: 0
	}

	public IConfigRemoteAssets RemoteAssets
	{
		 get { } //Length: 0
	}

	public IConfigDataSegments SegmentsConfig
	{
		 get { } //Length: 0
	}

	public IConfigShopPacks ShopPacks
	{
		 get { } //Length: 0
	}

	public IConfigSoftCurrency SoftCurrency
	{
		 get { } //Length: 0
	}

	public IConfigSubscribe SubscribeData
	{
		 get { } //Length: 0
	}

	public IConfigSummon Summon
	{
		 get { } //Length: 0
	}

	public IConfigTags Tags
	{
		 get { } //Length: 0
	}

	public IConfigTownHall TownHall
	{
		 get { } //Length: 0
	}

	public IConfigTraits Traits
	{
		 get { } //Length: 0
	}

	public IConfigTribes Tribes
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTutorialStage> TutorialStages
	{
		 get { } //Length: 0
	}

	public IConfigCards Units
	{
		 get { } //Length: 0
	}

	public IConfigWheelOfFortune WheelOfFortune
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnInitialized(Action value) { }

	public int CalculateRewardOrder(IDataModelItem item) { }

	public IConfigAbilities get_Abilities() { }

	public IConfigActivityRewards get_ActivityRewards() { }

	public IConfigAdInterstitial get_AdInterstitial() { }

	public IConfigAdRewards get_AdRewards() { }

	public IConfigAI get_AI() { }

	public IConfigCards get_AltarCards() { }

	public IConfigGodsUpgrade get_AltarsUpgrade() { }

	public IConfigAvatars get_Avatars() { }

	public IConfigCampaign get_Campaign() { }

	public IModuleConfigCards get_Cards() { }

	public IConfigCardSkins get_CardSkins() { }

	public IConfigCardUpgrade get_CardUpgrade() { }

	public ICodeContainerJint get_CodeContainerJint() { }

	public IConfigCompensations get_Compensations() { }

	public IConfigDecks get_ConfigDecks() { }

	public IConfigEquipment get_ConfigEquipment() { }

	public IConfigFoil get_ConfigFoil() { }

	public IConfigGuildDonationLimits get_ConfigGuildDonationLimits() { }

	public IConfigGuildLevel get_ConfigGuildLevel() { }

	public IConfigGuilds get_ConfigGuilds() { }

	public IConfigGuildShop get_ConfigGuildShop() { }

	public IConfigNotifications get_ConfigNotifications() { }

	public IConfigTextInputValidator get_ConfigTextInputValidator() { }

	public IConfigConverter get_Converter() { }

	public IModuleConfigCreator get_Creator() { }

	public IConfigDailyRewards get_DailyRewards() { }

	public IConfigData get_Data() { }

	public IConfigGuildWar get_DefaultConfigGuildWar() { }

	public IConfigDungeons get_Dungeons() { }

	public IConfigDailyEvents get_Events() { }

	public IFragmentSummonConfig get_FragmentSummon() { }

	public IConfigFusion get_Fuse() { }

	public IConfigGameData get_GameData() { }

	public IConfigCards get_GodCards() { }

	public IConfigGods get_Gods() { }

	public IConfigGodsSummon get_GodsSummon() { }

	public IConfigGodsUpgrade get_GodsUpgrade() { }

	public IConfigCards get_Heroes() { }

	public bool get_IsInitialize() { }

	public bool get_IsLoad() { }

	public IConfigLiveOps get_LiveOpsConfig() { }

	public IConfigLoot get_Loot() { }

	public ILootPackages get_LootPackages() { }

	public IConfigLoreViewRewards get_LoreViewRewards() { }

	public IConfigLuckyBoard get_LuckyBoard() { }

	public IConfigMain get_Main() { }

	public IConfigMarket get_Market() { }

	public IConfigMiniGames get_MiniGames() { }

	public IConfigMissions get_Missions() { }

	public IConfigOffersData get_Offers() { }

	public IPassiveIncomeBuildingsConfig get_PassiveIncomeBuildings() { }

	public IConfigPVP get_PVP() { }

	public IConfigRankLocks get_RankLocks() { }

	public IConfigRemoteAssets get_RemoteAssets() { }

	public IConfigDataSegments get_SegmentsConfig() { }

	public IConfigShopPacks get_ShopPacks() { }

	public IConfigSoftCurrency get_SoftCurrency() { }

	public IConfigSubscribe get_SubscribeData() { }

	public IConfigSummon get_Summon() { }

	public IConfigTags get_Tags() { }

	public IConfigTownHall get_TownHall() { }

	public IConfigTraits get_Traits() { }

	public IConfigTribes get_Tribes() { }

	public IReadOnlyList<IConfigTutorialStage> get_TutorialStages() { }

	public IConfigCards get_Units() { }

	public IConfigWheelOfFortune get_WheelOfFortune() { }

	public IConfigGuildWar GetConfigGuildWar(string shard) { }

	public void Initialize(IConfigGlobal globalConfig, Func<Boolean> isLoad) { }

	public UniTask Initialize(IDictionary<String, Entity> entityData) { }

	[CompilerGenerated]
	public void remove_OnInitialized(Action value) { }

}

